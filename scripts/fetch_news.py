#!/usr/bin/env python3
"""Fetch public RSS feeds and create a small, attributed news index for GitHub Pages.
Only titles, short RSS descriptions, dates and source links are stored; no full articles."""
import json, re, html, urllib.request, urllib.error
from datetime import datetime, timezone
from email.utils import parsedate_to_datetime
from pathlib import Path
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT / "docs" / "data" / "news.json"
FEEDS = [
    ("Công báo điện tử Chính phủ – Văn bản mới", "https://congbao.chinhphu.vn/cac_van_ban_moi_ban_hanh.rss", "law"),
    ("Công báo điện tử Chính phủ – Số công báo mới", "https://congbao.chinhphu.vn/cac_so_cong_bao_moi_dang.rss", "law"),
    ("Báo Thanh Niên – Pháp luật", "https://thanhnien.vn/rss/thoi-su/phap-luat.rss", "law"),
    ("VnExpress – Pháp luật", "https://vnexpress.net/rss/phap-luat.rss", "law"),
    ("Báo Điện tử Chính phủ", "https://baochinhphu.vn/rss", "society"),
    ("Bnews – Truyền thông chính sách", "https://bnews.vn/rss/truyen-thong-chinh-sach-44.rss", "law"),
    ("Báo Thanh Niên – Thời sự", "https://thanhnien.vn/rss/thoi-su.rss", "society"),
    ("VnExpress – Tin mới nhất", "https://vnexpress.net/rss/tin-moi-nhat.rss", "society"),
    ("Bnews – Kinh tế Việt Nam", "https://bnews.vn/rss/kinh-te-viet-nam-1.rss", "economy"),
    ("Báo Thanh Niên – Công nghệ", "https://thanhnien.vn/rss/cong-nghe.rss", "technology"),
]
HEADERS={"User-Agent":"MoiNgayMotDieuHay-NewsReader/1.0 (personal community news reader; contact: repository owner)"}
LAW_WORDS=["luật","nghị định","thông tư","quyết định","nghị quyết","công báo","văn bản quy phạm","có hiệu lực","chính sách","bộ luật","quốc hội","chính phủ"]
TAGS=[
 ("LuatMoi",["luật","bộ luật"]),("NghiDinh",["nghị định"]),("ThongTu",["thông tư"]),
 ("ChinhSachMoi",["chính sách","nghị quyết","quyết định"]),("Thue",["thuế","thu nhập cá nhân"]),
 ("BaoHiem",["bảo hiểm","bhxh","bảo hiểm y tế"]),("LaoDong",["lao động","việc làm","tiền lương"]),
 ("DatDai",["đất đai","sổ đỏ","nhà ở","bất động sản"]),("GiaoThong",["giao thông","đăng kiểm","giấy phép lái xe"]),
 ("GiaoDuc",["giáo dục","học phí","trường học"]),("YTe",["y tế","khám chữa bệnh","vaccine"]),
 ("CongNghe",["công nghệ","trí tuệ nhân tạo","ai","chuyển đổi số"]),("CanhBao",["lừa đảo","cảnh báo","giả mạo"])
]
def clean(value):
    value=html.unescape(re.sub(r"<[^>]+>"," ",value or ""))
    return re.sub(r"\s+"," ",value).strip()
def text_of(el, names):
    for name in names:
        found=el.find(name)
        if found is not None and found.text:return clean(found.text)
    return ""
def parse_date(value):
    if not value:return None
    try:
        d=parsedate_to_datetime(value)
        if d.tzinfo is None:d=d.replace(tzinfo=timezone.utc)
        return d.astimezone(timezone.utc).isoformat()
    except Exception:return None
def classify(title, description, fallback):
    text=(title+" "+description).lower()
    if any(w in text for w in LAW_WORDS):return "law"
    return fallback
def tags_for(title, description, category):
    text=(title+" "+description).lower();out=[]
    for tag,words in TAGS:
        if any(w in text for w in words):out.append(tag)
    if category=="law" and "ChinhSachMoi" not in out:out.append("ChinhSachMoi")
    return out[:6]
def fetch(feed):
    source,url,fallback=feed
    req=urllib.request.Request(url,headers=HEADERS)
    with urllib.request.urlopen(req,timeout=20) as response:
        raw=response.read(3_000_000)
    root=ET.fromstring(raw)
    channel=root.find("channel")
    entries=channel.findall("item") if channel is not None else root.findall(".//{*}entry")
    result=[]
    for item in entries[:35]:
        title=text_of(item,["title","{*}title"])
        link=text_of(item,["link","{*}link"])
        if not link:
            l=item.find("{*}link")
            if l is not None:link=l.attrib.get("href","")
        desc=text_of(item,["description","{*}description","{*}summary","{*}content"])
        date=text_of(item,["pubDate","{*}published","{*}updated","{*}pubDate"])
        if title and link.startswith("http"):
            category=classify(title,desc,fallback)
            result.append({"title":title[:280],"summary":desc[:650],"link":link,"source":source,
                "publishedAt":parse_date(date),"category":category,"tags":tags_for(title,desc,category)})
    return result
def main():
    items=[];failed=[]
    for feed in FEEDS:
        try:items.extend(fetch(feed));print("OK",feed[0])
        except Exception as exc:failed.append({"source":feed[0],"error":str(exc)[:180]});print("WARN",feed[0],exc)
    unique={}
    for item in items:unique[item["link"]]=item
    items=list(unique.values())
    items.sort(key=lambda x:x.get("publishedAt") or "",reverse=True)
    # Keep a manageable rolling window; law/policy items are retained preferentially.
    law=[x for x in items if x["category"]=="law"]
    other=[x for x in items if x["category"]!="law"]
    items=(law[:100]+other[:180])
    items.sort(key=lambda x:x.get("publishedAt") or "",reverse=True)
    OUTPUT.parent.mkdir(parents=True,exist_ok=True)
    payload={"updatedAt":datetime.now(timezone.utc).isoformat(),"items":items,"sourcesChecked":len(FEEDS),"sourcesFailed":failed}
    OUTPUT.write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding="utf-8")
    print(f"Saved {len(items)} items; {len(failed)} feeds failed.")
if __name__=="__main__":main()
