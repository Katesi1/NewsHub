using System.Security.Cryptography;
using System.Text;

namespace NewsHub.Worker.Services;

public class DuplicateCheckerService
{
    public static string ComputeUrlHash(string url)
    {
        var normalized = url.Trim().ToLowerInvariant();
        // Remove tracking params like utm_*
        var uri = new Uri(normalized);
        var cleanUrl = $"{uri.Scheme}://{uri.Host}{uri.AbsolutePath}";

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(cleanUrl));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

