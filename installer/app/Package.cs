// The app to install: the one packed with the installer, or the newest release when that is newer and its checksum fits.
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;

namespace StremioInstaller;

public sealed record Package(string File, string Version)
{
    const string Latest = "https://api.github.com/repos/danillovsky/stremio-tizen/releases/latest";
    const string Asset = "Stremio-Tizen.tpk";

    // next to the program (Windows), or in the app's Resources (Mac)
    public static string? Find(params string[] parts)
    {
        foreach (var root in new[] { AppContext.BaseDirectory, Path.Combine(AppContext.BaseDirectory, "..", "Resources") })
        {
            var path = Path.GetFullPath(Path.Combine(new[] { root }.Concat(parts).ToArray()));
            if (System.IO.File.Exists(path)) return path;
        }
        return null;
    }

    public static Package? Bundled()
    {
        var file = Find("package", Asset); var version = Find("package", "version.txt");
        return file is null || version is null ? null : new Package(file, System.IO.File.ReadAllText(version).Trim());
    }

    public static (string Version, string Url, string Sha256)? Release(string json)
    {
        try
        {
            using var d = JsonDocument.Parse(json);
            foreach (var a in d.RootElement.GetProperty("assets").EnumerateArray())
            {
                if (a.GetProperty("name").GetString() != Asset) continue;
                var url = a.GetProperty("browser_download_url").GetString() ?? "";
                var digest = a.TryGetProperty("digest", out var g) ? g.GetString() ?? "" : "";
                if (!url.StartsWith("https://github.com/danillovsky/stremio-tizen/") || !digest.StartsWith("sha256:")) return null;
                return (d.RootElement.GetProperty("tag_name").GetString()!.TrimStart('v'), url, digest[7..]);
            }
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException) { }
        return null;
    }

    // never throws: without a network, or on any doubt about the file, the packed one stays
    public static async Task<Package?> Newest(Package? bundled, CancellationToken ct)
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("stremio-installer", "1.0"));
            using var quick = CancellationTokenSource.CreateLinkedTokenSource(ct); quick.CancelAfter(TimeSpan.FromSeconds(8));
            if (Release(await http.GetStringAsync(Latest, quick.Token)) is not { } r) return bundled;
            if (bundled is not null && !Words.Newer(r.Version, bundled.Version)) return bundled;
            var bytes = await http.GetByteArrayAsync(r.Url, ct);
            if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(r.Sha256, StringComparison.OrdinalIgnoreCase)) return bundled;
            var dir = Directory.CreateTempSubdirectory("stremio-installer-").FullName;
            var file = Path.Combine(dir, Asset);
            await System.IO.File.WriteAllBytesAsync(file, bytes, ct);
            return new Package(file, r.Version);
        }
        catch when (!ct.IsCancellationRequested) { return bundled; }
    }
}
