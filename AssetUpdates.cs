using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

static class AssetUpdates
{
    internal record Entry(string Path, string Sha256, long Size, int Release);
    internal record Index(string AppId, int Revision, string MinLauncher, Entry[] Files);
    record Change(string Name, bool Existed);
    record Pending(string Backup, Change[] Changes);
    const string Repo = "03gomm/artea-updates";
    // Pinned game dependencies are distributed separately from this project.
    // The signed art catalog may never provide or override executable code.
    static readonly Entry[] GameFiles = [
        new("Data/ArteaAirportGuest.rb", "38483bd288250c999557f219303706f5f4594b13e380d83a1783bdcf5c5fc0d2", 6732, 0),
        new("Data/ArteaAvenues.rb", "7eb0e20c04617bfe624a767a734081e4d5a1c3e9ed631b87fe63fa42b0cebf32", 4315, 0),
        new("Data/ArteaBackcountry.rb", "e7547b9a568657f58b66c53ee3a53c05955408f196f37c9445f5558bf02f0752", 14053, 0),
        new("Data/ArteaBattlePresentation.rb", "33fb85824d847310b1f7f2db67555392e730a0bdd2f9692ef71a436a0f1df6d1", 17671, 0),
        new("Data/ArteaCaveFinds.rb", "940aeb5c314429abb6046dc9b11f8a7d1dbbf7f92b361d5d2598ed25b86e3be0", 1438, 0),
        new("Data/ArteaDeparture.rb", "eb52423edb7816e6f31ed7d4be86b76059e38a49b53f84622ff83028f1ba87a0", 63464, 0),
        new("Data/ArteaDispatch.rb", "6b5c966c01cf4d52e3d63bfbb12577569fbede23a17d1d960ad7a5bba01877dd", 8911, 0),
        new("Data/ArteaFerroGym.rb", "ad30bdcbd6eed6af6203d5bde12e77904518b3256d96dfc39205f8e186b6d9b0", 7048, 0),
        new("Data/ArteaFieldExpansion.rb", "df4fecd92ed526238b51417392c87f357a903527f121f94e5ba991bf18d61101", 5792, 0),
        new("Data/ArteaGuide.rb", "bd32cc73c27b589589c84a7db292c50e10d6bc213a19b2534a3688bb358b0b3c", 18013, 0),
        new("Data/ArteaGymCouriers.rb", "a4362123e7613c35b215ecaf1150260b074ad6a6a9ad7985ba1884fa2b363792", 3824, 0),
        new("Data/ArteaGyms.rb", "90525b730c3e6cdb4a018c6c5390d745f439593ca0e7f48c52b2d1c960bbc492", 11099, 0),
        new("Data/ArteaKorean.rb", "966a609d5e44c5dd9deb534f610f8ffa4d48a7ef97b6a370742d4bccf2f8230b", 5537, 0),
        new("Data/ArteaLeague.rb", "ce59b41d9183a82a767a1b3df410c1faa40184e840d79d8d8028b1df3a7e59b0", 23055, 0),
        new("Data/ArteaMarmo25D.rb", "89640c7c3bfd17d1caf2df452c653f192f016a23c4c1eb5b8b86a6cb3867ba33", 15965, 0),
        new("Data/ArteaMoveEffects.rb", "33faa4983e271265a45f48be0651e5145978561f9052c6b381aecb402cac00df", 11373, 0),
        new("Data/ArteaPokegear.rb", "9fb16aca46cc599bef35b057f421af57537f27c96db6eaeda951b478092a213b", 6711, 0),
        new("Data/ArteaPwt.rb", "fae72e830feecf1e20ddd23009ca69cc932fabf77f2e8c6d0efe2ded3051ec23", 9340, 0),
        new("Data/ArteaPwtField.rb", "981fb98c90019d08401a54d85d6b0f6dd046670cb4dd9532c5eaa9f382f5ec96", 3709, 0),
        new("Data/ArteaRegions.rb", "8fe7c352bafcffe2f6401cdbf506a00f1be195302d810ff4c38f7dc0764e81d5", 1574, 0),
        new("Data/ArteaRival.rb", "f24ca7101f6cdaa92b0defb93a141e147805c2b34b09df9bc1a5d1c4fa544469", 12579, 0),
        new("Data/ArteaStreets.rb", "ac582d530cc71e0c274e6d7ab91fa9ae178572e638c487531bb9d04dbb59f214", 9100, 0),
        new("Data/ArteaSupplies.rb", "aab005c7d5fbdeb15bb7586d1005931bd34c2f821189ad32f4d2219a8d05e8a2", 37471, 0),
        new("Data/ArteaTournament.rb", "f8261fc788086313c4b97b35f20764606678996b677b59135f217a20ea7a0e3b", 9902, 0),
        new("Data/ArteaTownAtlas.rb", "517fcfd1e66dae23e4c0102590b47b350731c9d76663e9ec836b447d5de2c73a", 14742, 0),
        new("Data/ArteaTrailEdges.rb", "d9f7b2423ff7f2cb8c7439f4274e4bae3ef35769248d1038cd832d436af3f08d", 12526, 0),
        new("Data/ArteaTrainerAI.rb", "d82df6870094c80b45efe76fd871aa6f296f50b571419ee54d606d41dc53bb17", 27476, 0),
        new("Data/ArteaTrainerCoverage.rb", "96bbe25cf9800bb0ccc05675f70f4f970f77ec026d1fc9e82f4031938c9bea82", 17705, 0),
        new("Data/ArteaWayfinding.rb", "ec6f1fad06c09a09258452b4a74b1988e31b113b3ddfb05b989e17dec9c40ad6", 6935, 0)
    ];
    static string State => Path.Combine(Library.Root, "assets.signed.json");
    static string Journal => Path.Combine(Library.Root, "assets.pending.json");
    static readonly HttpClient Web = new() { Timeout = TimeSpan.FromSeconds(20), MaxResponseContentBufferSize = 8388608 };

    internal static byte[] SignedBody(byte[] envelope)
    {
        using var doc = JsonDocument.Parse(envelope);
        byte[] body = doc.RootElement.GetProperty("body").GetBytesFromBase64();
        byte[] sig = doc.RootElement.GetProperty("sig").GetBytesFromBase64();
        using var rsa = RSA.Create();
        using var key = new StreamReader(App.Resource("public-key"));
        rsa.FromXmlString(key.ReadToEnd());
        if (!rsa.VerifyData(body, sig, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
            throw new CryptographicException("업데이트 서명이 일치하지 않습니다.");
        return body;
    }

    static string Target(string name)
    {
        bool ok = Regex.IsMatch(name, @"\A(?:Graphics/.+\.(?:png|bmp|jpg|jpeg|gif)|Audio/.+\.(?:ogg|wav|mp3|mid|midi|flac)|Fonts/[^/]+\.(?:ttf|otf|txt)|Data/(?:Map\d{3,}|MapInfos|Actors|Animations|Armors|Classes|CommonEvents|Enemies|Items|PkmnAnimations|Skills|States|System|Tilesets|Troops|Weapons)\.rxdata|Data/[A-Za-z0-9_-]+\.dat|Data/Artea[A-Za-z0-9_-]+\.bin|CREDITS-[A-Za-z0-9_-]+\.md)\z", RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        if ((!ok && !GameFiles.Any(g => g.Path == name)) || name.Contains('\\')) throw new InvalidDataException("지원하지 않는 파일입니다.");
        string full = Library.Runtime;
        foreach (string part in name.Split('/'))
        {
            if (part.Length == 0 || part.StartsWith('.') || part.EndsWith('.') || part.Trim() != part ||
                part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                Regex.IsMatch(part, @"^(?:CON|AUX|NUL|PRN|COM[1-9]|LPT[1-9])(?:\.|$)", RegexOptions.IgnoreCase))
                throw new InvalidDataException("경로 오류");
            full = Path.Combine(full, part);
            if ((File.Exists(full) || Directory.Exists(full)) && File.GetAttributes(full).HasFlag(FileAttributes.ReparsePoint))
                throw new IOException("연결된 경로는 갱신할 수 없습니다.");
        }
        return full;
    }

    static Index Read(byte[] raw)
    {
        var index = JsonSerializer.Deserialize<Index>(SignedBody(raw))!;
        if (index.AppId != "ArteaAssets/1" || index.Revision < 1 || index.Files.Length > 30000 ||
            Version.Parse(index.MinLauncher) > Version.Parse(App.Version))
            throw new InvalidDataException("새 런처가 필요합니다.");
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in index.Files)
        {
            if (e.Path.EndsWith(".rb",StringComparison.OrdinalIgnoreCase) || !seen.Add(Target(e.Path)) || e.Size is < 0 or > 268435456 || e.Release < 1 || e.Release > index.Revision ||
                (e.Size == 0 ? e.Sha256 != "" : !Regex.IsMatch(e.Sha256, @"\A[0-9a-f]{64}\z")))
                throw new InvalidDataException("에셋 목록 오류");
        }
        return index;
    }

    static void Atomic(string path, byte[] bytes)
    {
        var temp = path + ".new";
        File.WriteAllBytes(temp, bytes);
        File.Move(temp, path, true);
    }

    internal static void Recover()
    {
        if (!File.Exists(Journal)) return;
        var pending = JsonSerializer.Deserialize<Pending>(File.ReadAllBytes(Journal))!;
        if (!Guid.TryParseExact(pending.Backup, "N", out _)) throw new InvalidDataException();
        string backup = Path.Combine(Library.Root, "backups", pending.Backup);
        foreach (var c in pending.Changes.Reverse())
        {
            string path = Target(c.Name);
            if (c.Existed)
            {
                string source=Path.Combine(backup,c.Name);
                if (!File.Exists(path) || Library.Hash(source)!=Library.Hash(path)) File.Copy(source,path,true);
            }
            else if (File.Exists(path)) File.Delete(path);
        }
        string state = Path.Combine(backup, "previous.signed.json");
        if (File.Exists(state)) Atomic(State, File.ReadAllBytes(state));
        else File.Delete(State);
        File.Delete(Journal);
        App.Log("restored previous assets");
    }

    // Revision 4 packs hundreds of small images into one immutable delta.
    // Never interpret archive names as paths. Only stage the signed catalog's hashes.
    static async Task FetchBundle(HttpClient client, List<Entry> todo, string stage)
    {
        var items = todo.Where(e => e.Release == 4 && e.Size > 0).DistinctBy(e => e.Sha256).ToArray();
        if (items.Length == 0) return;
        string file = Path.Combine(stage, "revision4.zip");
        await Fetch(client, new Entry("revision4", "487b94c176ab87fb975f2f5f0dee3daeaf909d87a78ff1a360df76dcde472392", 3064623, 4), file);
        using var zip = ZipFile.OpenRead(file);
        foreach (var e in items)
        {
            var item = zip.GetEntry(e.Sha256 + ".dat");
            if (item == null || item.Length != e.Size) throw new InvalidDataException("변경 파일 크기 오류");
            string output = Path.Combine(stage, e.Sha256);
            using (var input = item.Open())
            using (var dest = File.Create(output)) await input.CopyToAsync(dest);
            if (new FileInfo(output).Length != e.Size || !Library.Hash(output).Equals(e.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("변경 파일 검증 실패");
        }
    }

    static async Task Fetch(HttpClient client, Entry e, string output)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(4));
        var token = timeout.Token;
        string url = e.Release == 0 ?
            $"https://github.com/{Repo}/releases/download/desktop-v{App.Version}/{Path.GetFileName(e.Path)}" :
            $"https://github.com/{Repo}/releases/download/assets-r{e.Release}/{e.Sha256}.dat";
        using var source = await client.GetStreamAsync(url, token);
        await using var file = File.Create(output);
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buf = new byte[65536];
        long size = 0;
        int n;
        while ((n = await source.ReadAsync(buf, token)) > 0)
        {
            size += n;
            if (size > e.Size) throw new InvalidDataException();
            sha.AppendData(buf, 0, n);
            await file.WriteAsync(buf.AsMemory(0,n), token);
        }
        if (size != e.Size || Convert.ToHexStringLower(sha.GetHashAndReset()) != e.Sha256)
            throw new InvalidDataException("에셋 검증 실패");
        App.Log($"verified {e.Path} {size} bytes");
    }

    internal static async Task Check(IProgress<string> progress, HttpClient? transport = null)
    {
        if (!Library.Ready) return;
        Library.EnsureIdle();
        Recover();
        var client = transport ?? Web;
        progress.Report("게임 데이터와 에셋을 확인하고 있습니다.");
        byte[] raw = await client.GetByteArrayAsync($"https://raw.githubusercontent.com/{Repo}/main/desktop/assets.json?t={DateTimeOffset.UtcNow.ToUnixTimeSeconds()}");
        var index = Read(raw);
        if (index.Revision < 9) throw new InvalidDataException("1.0.10 게임 데이터가 아직 준비되지 않았습니다. 잠시 후 다시 확인해 주세요.");
        if (File.Exists(State))
        {
            var prior = File.ReadAllBytes(State);
            var old = Read(prior);
            if (index.Revision < old.Revision || (index.Revision == old.Revision && !SignedBody(raw).SequenceEqual(SignedBody(prior))))
                throw new InvalidDataException("이전 배포 목록을 거부했습니다.");
            if (old.Files.Select(x => x.Path).Except(index.Files.Select(x => x.Path),StringComparer.OrdinalIgnoreCase).Any())
                throw new InvalidDataException("누적 변경 목록 누락");
        }
        var todo = new List<Entry>();
        foreach (var e in index.Files.Concat(GameFiles))
        {
            string file = Target(e.Path);
            if (File.Exists(file) ? e.Size == 0 || new FileInfo(file).Length != e.Size ||
                !Library.Hash(file).Equals(e.Sha256,StringComparison.OrdinalIgnoreCase) : e.Size != 0) todo.Add(e);
        }
        App.Log($"assets r{index.Revision} pending {todo.Count}/{index.Files.Length + GameFiles.Length}");
        if (todo.Count == 0)
        {
            if (!File.Exists(State) || !File.ReadAllBytes(State).SequenceEqual(raw)) Atomic(State, raw);
            return;
        }
        var id = Guid.NewGuid().ToString("N");
        var stage = Path.Combine(Library.Root, "stage-" + id);
        var backup = Path.Combine(Library.Root, "backups", id);
        Directory.CreateDirectory(stage);
        try
        {
            await FetchBundle(client, todo, stage);
            int done=0;
            foreach (var e in todo.Where(e => e.Size > 0))
            {
                progress.Report($"변경 파일 받는 중   {++done} / {todo.Count}");
                string content = Path.Combine(stage, e.Sha256);
                if (!File.Exists(content)) await Fetch(client,e,content);
                string staged = Path.Combine(stage,"ready",e.Path);
                Directory.CreateDirectory(Path.GetDirectoryName(staged)!);
                File.Copy(content, staged);
            }
            Library.EnsureIdle();
            Directory.CreateDirectory(backup);
            Library.BackupReports(backup);
            if (File.Exists(State)) File.Copy(State, Path.Combine(backup, "previous.signed.json"));
            var changes = todo.Select(e => new Change(e.Path,File.Exists(Target(e.Path)))).ToArray();
            foreach (var c in changes.Where(c => c.Existed))
            {
                string path = Path.Combine(backup, c.Name);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.Copy(Target(c.Name), path);
            }
            Atomic(Journal, JsonSerializer.SerializeToUtf8Bytes(new Pending(id,changes)));
            try
            {
                foreach (var e in todo)
                {
                    string file = Target(e.Path);
                    if (e.Size == 0) File.Delete(file);
                    else
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                        File.Move(Path.Combine(stage,"ready",e.Path),file,true);
                    }
                }
                Atomic(State, raw);
                File.Delete(Journal);
            }
            catch { Recover(); throw; }
            App.Log($"assets r{index.Revision} applied {todo.Count}");
        }
        finally { if (Directory.Exists(stage)) Directory.Delete(stage,true); }
    }
}
