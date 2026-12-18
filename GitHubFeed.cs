using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Velopack;
using Velopack.Logging;
using Velopack.Sources;

sealed class GitHubFeed : IUpdateSource
{
    const string Repo = "03gomm/artea-updates";
    static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(45), MaxResponseContentBufferSize = 2097152 };

    internal static VelopackAssetFeed Verify(byte[] envelope)
    {
        var body = AssetUpdates.SignedBody(envelope);
        var feed = VelopackAssetFeed.FromJson(Encoding.UTF8.GetString(body));
        foreach (var a in feed.Assets)
            if (a.PackageId != "ArteaDesktop" || Path.GetFileName(a.FileName) != a.FileName ||
                a.SHA256?.Length != 64 || a.Size <= 0 || a.Size > 268435456)
                throw new InvalidDataException("배포 목록이 잘못되었습니다.");
        return feed;
    }

    public async Task<VelopackAssetFeed> GetReleaseFeed(IVelopackLogger logger, string? appId,
        string? channel, Guid? stagingId, VelopackAsset? latestLocalRelease)
    {
        string url = $"https://raw.githubusercontent.com/{Repo}/main/desktop/stable.json?t={DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        return Verify(await Client.GetByteArrayAsync(url));
    }

    public async Task DownloadReleaseEntry(IVelopackLogger logger, VelopackAsset releaseEntry,
        string localFile, Action<int> progress, CancellationToken cancelToken)
    {
        var a = releaseEntry;
        if (a.Type != VelopackAssetType.Delta)
            throw new InvalidOperationException("차등 패치가 없습니다. 최신 설치본을 사용해 주세요.");
        string url = $"https://github.com/{Repo}/releases/download/desktop-v{a.Version}/{Uri.EscapeDataString(a.FileName)}";
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancelToken);
        budget.CancelAfter(TimeSpan.FromMinutes(3));
        using var stream = await Client.GetStreamAsync(url, budget.Token);
        await using var output = File.Create(localFile);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] buf = new byte[65536];
        long total = 0;
        int count;
        while ((count = await stream.ReadAsync(buf, budget.Token)) != 0)
        {
            total += count;
            if (total > a.Size) throw new InvalidDataException();
            hash.AppendData(buf, 0, count);
            await output.WriteAsync(buf.AsMemory(0, count), budget.Token);
            progress((int)(100 * total / a.Size));
        }
        if (total != a.Size || !Convert.ToHexString(hash.GetHashAndReset()).Equals(a.SHA256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("패치 검증에 실패했습니다.");
        App.Log($"verified {a.FileName} {total} bytes");
    }
}
