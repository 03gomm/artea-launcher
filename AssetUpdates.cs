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
        new("Data/ArteaBackcountry.rb", "5066a0a952ca9833212dcaaae8c96c311e7bb60830c4c6eff890727dc20a8b87", 27393, 0),
        new("Data/ArteaBattleAudio.rb", "c59cd41448561af6624845d51bfcea102e2d55bdfb69bbd0355dbaa588869816", 10741, 0),
        new("Data/ArteaBattleForms.rb", "a5eb985a9c704877bbaf957198d79aacccc877dd9d372028ca8af4e90bc10588", 19321, 0),
        new("Data/ArteaBattlePresentation.rb", "7e558337a86b1308e961f35e21ccdca72b4d54fd70aec6cb3e9216fa2fecb82b", 20216, 0),
        new("Data/ArteaCaveFinds.rb", "940aeb5c314429abb6046dc9b11f8a7d1dbbf7f92b361d5d2598ed25b86e3be0", 1438, 0),
        new("Data/ArteaDeparture.rb", "c17838477800e43cd998303590694921539740d3c1314fa9fb46c9b54f4cd7ce", 63667, 0),
        new("Data/ArteaDispatch.rb", "6b5c966c01cf4d52e3d63bfbb12577569fbede23a17d1d960ad7a5bba01877dd", 8911, 0),
        new("Data/ArteaFerroGym.rb", "ad30bdcbd6eed6af6203d5bde12e77904518b3256d96dfc39205f8e186b6d9b0", 7048, 0),
        new("Data/ArteaFieldExpansion.rb", "df4fecd92ed526238b51417392c87f357a903527f121f94e5ba991bf18d61101", 5792, 0),
        new("Data/ArteaFinale.rb", "01adfc09abe8d577a47d859d44c6fe96963797173db3d2dfe44d6464151085e7", 11922, 0),
        new("Data/ArteaFormEffects.rb", "7b8e7c79e120ba4a48d705e28f5b39f5230b9ebc830dde29c44a13dd23bd3dd4", 12341, 0),
        new("Data/ArteaGuide.rb", "f46a1d468f08264783b26a25e3a96b183750b5bb1f906925ca6ccb2ae5d0bb34", 17710, 0),
        new("Data/ArteaGymCouriers.rb", "a4362123e7613c35b215ecaf1150260b074ad6a6a9ad7985ba1884fa2b363792", 3824, 0),
        new("Data/ArteaGymGimmicks.rb", "51ed26db5018a50f517e20fa38cf0ccacc444c0fd07381953e56be7b7039ff33", 29607, 0),
        new("Data/ArteaGyms.rb", "90525b730c3e6cdb4a018c6c5390d745f439593ca0e7f48c52b2d1c960bbc492", 11099, 0),
        new("Data/ArteaKorean.rb", "966a609d5e44c5dd9deb534f610f8ffa4d48a7ef97b6a370742d4bccf2f8230b", 5537, 0),
        new("Data/ArteaLeague.rb", "ca8f3a277de05ef6939c758b6f39ce60de5e2fbea5aeb8b611986caef196efa9", 24063, 0),
        new("Data/ArteaLegendaryResearch.rb", "faa30ee07bda90dbfd7717c8bda7cbe0f6a6083c7b1fbf6c05db0cb34f1eaf6a", 16153, 0),
        new("Data/ArteaMarmo25D.rb", "eb814768f6d48015af1141da090d984c33a900953d1b60e6d86bd9638bd6c47a", 16713, 0),
        new("Data/ArteaMasters.rb", "80cc38cf7a87e7bcfef81ac1d53a5941aeda78c455ce3a48eba31d1a54fed056", 27179, 0),
        new("Data/ArteaMoveEffects.rb", "7d5af613df73b2bcb1308e143041529bc866af15f24d1173806c1571f57903c5", 11386, 0),
        new("Data/ArteaMythical.rb", "ca0a73b81e9783a5e8efa7abb153c81b2ece7e559a8efa08b44086747fccff81", 8336, 0),
        new("Data/ArteaNationalAbilities.rb", "d888d1aac7d3807fdacd4a72f2503dcd639ac5afb63c5b1c4b4af6e346a85ddc", 11639, 0),
        new("Data/ArteaParadox.rb", "7b5f757df479c2731d992183be773664840a3367e5447ba081d2440f8be7df0e", 6814, 0),
        new("Data/ArteaPeople.rb", "f1c7a0d389e80ed36576c6a50fcf05f70c61e1c375879be98b2e5f6e085d4995", 10552, 0),
        new("Data/ArteaPlayerGimmicks.rb", "7012670c0ea5ad3dfc7621bc262af1dc6ae2c6611e13e27a0ba02e9ce5dfd8d7", 24688, 0),
        new("Data/ArteaPokegear.rb", "9fb16aca46cc599bef35b057f421af57537f27c96db6eaeda951b478092a213b", 6711, 0),
        new("Data/ArteaPostgame.rb", "3c73056d57eff4b9f76b911028141d0857824d8df5e6b283b953ff0748a221ab", 36449, 0),
        new("Data/ArteaPwt.rb", "1d274bf1ff79fa8f15d0be148000ec51a0e1bc661d0877d356f283af72511cab", 15228, 0),
        new("Data/ArteaPwtField.rb", "981fb98c90019d08401a54d85d6b0f6dd046670cb4dd9532c5eaa9f382f5ec96", 3709, 0),
        new("Data/ArteaRegions.rb", "8fe7c352bafcffe2f6401cdbf506a00f1be195302d810ff4c38f7dc0764e81d5", 1574, 0),
        new("Data/ArteaRiftEncounters.rb", "3f8a0a7b77d48cb011d69b0f2a967e96013c0a01f388d5c11d24328c62e6543c", 6557, 0),
        new("Data/ArteaRival.rb", "fbd03b79a9a7704dc3570c92fb34bdb75c8afe8ab1f7ab8094a16e16fb38fade", 12585, 0),
        new("Data/ArteaRoadBattles.rb", "2db2410e9238ebd05c50f295b5d797bd157b529962e1974ea6076290cc5ddd32", 27896, 0),
        new("Data/ArteaSkySeal.rb", "6ddaf050482bc5149376d3ae6480d259f676533509fe96857494e613b18c1f49", 25345, 0),
        new("Data/ArteaStreets.rb", "1e9c60fc5a9e7a6e5b602fa7db6357fed4b25d5cafaaf55127334506798622f2", 10841, 0),
        new("Data/ArteaSupplies.rb", "248409ca989583b72b9e261408c5698cf03c45f4b8c9dbec9966ea8dead177a0", 43001, 0),
        new("Data/ArteaTournament.rb", "b32c6070cf1e5b37dfc18a4a6403be8d964ab00296ac39b5d10d2ba29157585c", 42308, 0),
        new("Data/ArteaTownAtlas.rb", "517fcfd1e66dae23e4c0102590b47b350731c9d76663e9ec836b447d5de2c73a", 14742, 0),
        new("Data/ArteaTrailEdges.rb", "fb2f4d2d5ac4be11ecf1c012d90cc6651a4bae05d56266ce0eb44b4a7132000d", 12904, 0),
        new("Data/ArteaTrainerAI.rb", "695f430aee9c91e7b99aa3dfd89c6ef218aafaeb5260be77869d904c3f2f1d9a", 48682, 0),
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
        bool ok = Regex.IsMatch(name, @"\A(?:Graphics/.+\.(?:png|bmp|jpg|jpeg|gif)|Audio/.+\.(?:ogg|wav|mp3|mid|midi|flac)|Movies/[^/]+\.ogv|Fonts/[^/]+\.(?:ttf|otf|txt)|Data/(?:Map\d{3,}|MapInfos|Actors|Animations|Armors|Classes|CommonEvents|Enemies|Items|PkmnAnimations|Skills|States|System|Tilesets|Troops|Weapons)\.rxdata|Data/[A-Za-z0-9_-]+\.dat|Data/Artea[A-Za-z0-9_-]+\.bin|CREDITS-[A-Za-z0-9_-]+\.md)\z", RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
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
    static async Task FetchBundle(HttpClient client, List<Entry> todo, string stage, Entry bundle)
    {
        var items = todo.Where(e => e.Release == bundle.Release && e.Size > 0).DistinctBy(e => e.Sha256).ToArray();
        if (items.Length == 0) return;
        string file = Path.Combine(stage, bundle.Path + ".zip");
        await Fetch(client, bundle, file);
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
        if (index.Revision < 12) throw new InvalidDataException("1.0.12 게임 데이터가 아직 준비되지 않았습니다. 잠시 후 다시 확인해 주세요.");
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
            await FetchBundle(client, todo, stage, new Entry("revision4", "487b94c176ab87fb975f2f5f0dee3daeaf909d87a78ff1a360df76dcde472392", 3064623, 4));
            await FetchBundle(client, todo, stage, new Entry("revision12", "c527e640374fdc27cd13188c6c32846606fb246426fa466af607edbc09f4ce8c", 40833940, 12));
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
