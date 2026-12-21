#!/usr/bin/env python3
"""Collect attributed RSS headlines and preserve the archive until manually removed."""
import json, re, html, urllib.request
from datetime import datetime, timezone
from email.utils import parsedate_to_datetime
from pathlib import Path
import xml.etree.ElementTree as ET

ROOT=Path(__file__).resolve().parents[1]
OUTPUT=ROOT/"docs"/"data"/"news.json"
FEEDS=[
("Công báo Chính phủ – Văn bản mới","https://congbao.chinhphu.vn/cac_van_ban_moi_ban_hanh.rss","law"),
("Công báo Chính phủ – Số công báo mới","https://congbao.chinhphu.vn/cac_so_cong_bao_moi_dang.rss","law"),
("Báo Điện tử Chính phủ","https://baochinhphu.vn/rss","society"),
("VnExpress – Pháp luật","https://vnexpress.net/rss/phap-luat.rss","law"),
("VnExpress – Thời sự","https://vnexpress.net/rss/thoi-su.rss","society"),
("VnExpress – Tin mới","https://vnexpress.net/rss/tin-moi-nhat.rss","society"),
("Thanh Niên – Pháp luật","https://thanhnien.vn/rss/thoi-su/phap-luat.rss","law"),
("Thanh Niên – Thời sự","https://thanhnien.vn/rss/thoi-su.rss","society"),
("Thanh Niên – Công nghệ","https://thanhnien.vn/rss/cong-nghe.rss","technology"),
("Bnews – Truyền thông chính sách","https://bnews.vn/rss/truyen-thong-chinh-sach-44.rss","law"),
("Bnews – Kinh tế Việt Nam","https://bnews.vn/rss/kinh-te-viet-nam-1.rss","economy"),
]
HEADERS={"User-Agent":"Mozilla/5.0 (compatible; MoiNgayMotDieuHay/1.0; +https://github.com/Katesi1/NewsHub)"}
LAW=["luật","nghị định","thông tư","quyết định","nghị quyết","công báo","văn bản quy phạm","có hiệu lực","chính sách","bộ luật","quốc hội","chính phủ"]
TAG_RULES=[
("LuatMoi",["luật","bộ luật"]),("NghiDinh",["nghị định"]),("ThongTu",["thông tư"]),
("ChinhSachMoi",["chính sách","nghị quyết","quyết định"]),("Thue",["thuế"]),
("BaoHiem",["bảo hiểm","bhxh"]),("LaoDong",["lao động","việc làm","tiền lương"]),
("DatDai",["đất đai","sổ đỏ","nhà ở"]),("GiaoThong",["giao thông","đăng kiểm","giấy phép lái xe"]),
("GiaoDuc",["giáo dục","học phí"]),("YTe",["y tế","khám chữa bệnh"]),
("CongNghe",["công nghệ","trí tuệ nhân tạo","ai","chuyển đổi số"]),("CanhBao",["lừa đảo","cảnh báo","giả mạo"])]
def clean(s):
    return re.sub(r"\s+"," ",html.unescape(re.sub(r"<[^>]*>"," ",s or ""))).strip()
def child_text(el,*names):
    for name in names:
        x=el.find(name)
        if x is not None and x.text:return clean(x.text)
    return ""
def parse_date(s):
    if not s:return None
    try:
        d=parsedate_to_datetime(s)
        if d.tzinfo is None:d=d.replace(tzinfo=timezone.utc)
        return d.astimezone(timezone.utc).isoformat()
    except Exception:
        try:
            d=datetime.fromisoformat(s.replace("Z","+00:00"))
            if d.tzinfo is None:d=d.replace(tzinfo=timezone.utc)
            return d.astimezone(timezone.utc).isoformat()
        except Exception:return None
def classify(title,desc,fallback):
    t=(title+" "+desc).lower()
    if any(w in t for w in LAW):return "law"
    return fallback
def image_url(item):
    # Prefer publisher-provided RSS media/enclosure images; keep original attribution.
    for node in item.findall(".//{*}content")+item.findall(".//{*}thumbnail")+item.findall(".//{*}enclosure"):
        url=node.attrib.get("url") or node.attrib.get("href")
        kind=node.attrib.get("type","")
        if url and url.startswith("https://") and (not kind or kind.startswith("image/")):
            return url
    return None

def fetch(feed):
    source,url,fallback=feed
    req=urllib.request.Request(url,headers=HEADERS)
    with urllib.request.urlopen(req,timeout=25) as res: raw=res.read(4_000_000)
    root=ET.fromstring(raw)
    entries=root.findall(".//item") or root.findall(".//{*}entry")
    found=[]
    for item in entries[:60]:
        title=child_text(item,"title","{*}title")
        link=child_text(item,"link")
        if not link:
            x=item.find("{*}link")
            if x is not None:link=x.attrib.get("href","")
        desc=child_text(item,"description","{*}summary","{*}content")
        pub=child_text(item,"pubDate","{*}published","{*}updated")
        if title and link.startswith("http"):
            cat=classify(title,desc,fallback); text=(title+" "+desc).lower()
            tags=[tag for tag,words in TAG_RULES if any(w in text for w in words)]
            if cat=="law" and "ChinhSachMoi" not in tags:tags.append("ChinhSachMoi")
            found.append({"id":link,"title":title[:300],"summary":desc[:1800],"link":link,"source":source,"publishedAt":parse_date(pub),"category":cat,"tags":tags[:8],"image":image_url(item)})
    return found
def main():
    now=datetime.now(timezone.utc); items=[]; failed=[]
    for feed in FEEDS:
        try:
            batch=fetch(feed);items.extend(batch);print("OK",feed[0],len(batch))
        except Exception as e:
            failed.append({"source":feed[0],"error":str(e)[:220]});print("WARN",feed[0],str(e)[:180])
    # Merge with previous snapshots so older news does not disappear on every refresh.
    try:
        old=json.loads(OUTPUT.read_text(encoding="utf-8")).get("items",[])
    except Exception:old=[]
    merged={}
    for item in old+items:
        key=item.get("link") or item.get("id")
        if key:
            previous=merged.get(key,{})
            if not item.get("image") and previous.get("image"):item["image"]=previous["image"]
            merged[key]=item
    retained=[]
    for item in merged.values():
        # Keep entries with missing/unparseable dates too; archive removal is manual.
        retained.append(item)
    retained.sort(key=lambda x:x.get("publishedAt") or "",reverse=True)
    payload={"updatedAt":now.isoformat(),"items":retained[:1000],"sourcesChecked":len(FEEDS),"sourcesFailed":failed,"archiveDays":None}
    OUTPUT.parent.mkdir(parents=True,exist_ok=True)
    OUTPUT.write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding="utf-8")
    print("Saved",len(retained),"items;",len(failed),"feeds failed.")
if __name__=="__main__":main()
