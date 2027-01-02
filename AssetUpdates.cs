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
        new("Data/ArteaBackcountry.rb", "1031d68584f877206511ec44fb93c85b883669e231eb112b4c089cacbed63b50", 27329, 0),
        new("Data/ArteaBattleAudio.rb", "c59cd41448561af6624845d51bfcea102e2d55bdfb69bbd0355dbaa588869816", 10741, 0),
        new("Data/ArteaBattleForms.rb", "a5eb985a9c704877bbaf957198d79aacccc877dd9d372028ca8af4e90bc10588", 19321, 0),
        new("Data/ArteaBattlePresentation.rb", "7e558337a86b1308e961f35e21ccdca72b4d54fd70aec6cb3e9216fa2fecb82b", 20216, 0),
        new("Data/ArteaCaveFinds.rb", "940aeb5c314429abb6046dc9b11f8a7d1dbbf7f92b361d5d2598ed25b86e3be0", 1438, 0),
        new("Data/ArteaDeparture.rb", "23f3bfa782fa07909f14180d4fd51fe5c7393a214c76e84992cbab543465f81f", 63658, 0),
        new("Data/ArteaDiscovery.rb", "3a651180ae302ee34271de2d4369193d38e69f950bf3820fd94c0d421dad37e5", 6754, 0),
        new("Data/ArteaDispatch.rb", "90fa1abf8cec13a5ab23bcde848a162b6bf248e23b78cc5add5050bd5f98b968", 8809, 0),
        new("Data/ArteaFerroGym.rb", "ad30bdcbd6eed6af6203d5bde12e77904518b3256d96dfc39205f8e186b6d9b0", 7048, 0),
        new("Data/ArteaFieldExpansion.rb", "97ffccaf1446fa210cf52117b70f7f40b92b8c4dbda58a4c19ccaf251b800f90", 5807, 0),
        new("Data/ArteaFinale.rb", "9f9b6815bbf46f1ad1f79fc81c9824a834d02f9b5489a05ab3d950a06d2d1656", 12769, 0),
        new("Data/ArteaFormEffects.rb", "7b8e7c79e120ba4a48d705e28f5b39f5230b9ebc830dde29c44a13dd23bd3dd4", 12341, 0),
        new("Data/ArteaGuide.rb", "51fde26970628b9192bef1d9c18962252dde43512668477e333cb204889aa80d", 20573, 0),
        new("Data/ArteaGymCouriers.rb", "0037528297eb0134ab57d415e9f3f8eec6f61056d058259326cfa42c670ebb0b", 3841, 0),
        new("Data/ArteaGymGimmicks.rb", "51ed26db5018a50f517e20fa38cf0ccacc444c0fd07381953e56be7b7039ff33", 29607, 0),
        new("Data/ArteaGyms.rb", "90525b730c3e6cdb4a018c6c5390d745f439593ca0e7f48c52b2d1c960bbc492", 11099, 0),
        new("Data/ArteaKorean.rb", "46d2f1b31653af52f5760ec6efc57880650e5fd691d123359494a575bf280825", 5871, 0),
        new("Data/ArteaLeague.rb", "42cd0fa72542ebf063ded12931b91344923828f7cb7fcb9c923db0d51a24eea6", 23964, 0),
        new("Data/ArteaLegendaryResearch.rb", "423cc061a83cda8d74621663df167277c19d22c61afbc14ac5d37087be854587", 16085, 0),
        new("Data/ArteaMarmo25D.rb", "eb814768f6d48015af1141da090d984c33a900953d1b60e6d86bd9638bd6c47a", 16713, 0),
        new("Data/ArteaMasters.rb", "80cc38cf7a87e7bcfef81ac1d53a5941aeda78c455ce3a48eba31d1a54fed056", 27179, 0),
        new("Data/ArteaMoveEffects.rb", "7d5af613df73b2bcb1308e143041529bc866af15f24d1173806c1571f57903c5", 11386, 0),
        new("Data/ArteaMythical.rb", "77862e1cdc4b17b98f9cf4bf3744ed2f1948289953aba2e7421a37ffce83ef79", 8302, 0),
        new("Data/ArteaNationalAbilities.rb", "d888d1aac7d3807fdacd4a72f2503dcd639ac5afb63c5b1c4b4af6e346a85ddc", 11639, 0),
        new("Data/ArteaParadox.rb", "9353372471e710c0e7b6e737c8dee8cb49266e95f5a6f2b01275d1ba10b51eef", 6954, 0),
        new("Data/ArteaPeople.rb", "4c74a0a1c5e9fcc21262ae09318bfd168a5190f1b2b4bd5ea6e56e0467ab74a1", 12381, 0),
        new("Data/ArteaPlayerGimmicks.rb", "87636632aa8ad3ad04ad6399f6ed28db2e079302bea0638062cdd176e7cb69ee", 27479, 0),
        new("Data/ArteaPokegear.rb", "9fb16aca46cc599bef35b057f421af57537f27c96db6eaeda951b478092a213b", 6711, 0),
        new("Data/ArteaPostgame.rb", "31e440d2722b202b86bdff0c005fd8b07c68384ab0e8778fcabf899ca97f2515", 37620, 0),
        new("Data/ArteaProfessorGifts.rb", "8f82fa4048b220e2665d32c4e1014d1825be28f0a413859fe684b3f57a579961", 10412, 0),
        new("Data/ArteaPwt.rb", "1d274bf1ff79fa8f15d0be148000ec51a0e1bc661d0877d356f283af72511cab", 15228, 0),
        new("Data/ArteaPwtField.rb", "981fb98c90019d08401a54d85d6b0f6dd046670cb4dd9532c5eaa9f382f5ec96", 3709, 0),
        new("Data/ArteaRegions.rb", "56240fb3d4d387ddc2053a52d196891c1be8b3dac616595a1e9478836064728c", 1677, 0),
        new("Data/ArteaRiftEncounters.rb", "ffff8ef4dd926fa719dee925f1fc87869827e60ba6e03acea15cb0c8a2df12fa", 6779, 0),
        new("Data/ArteaRival.rb", "fbd03b79a9a7704dc3570c92fb34bdb75c8afe8ab1f7ab8094a16e16fb38fade", 12585, 0),
        new("Data/ArteaRoadBattles.rb", "2db2410e9238ebd05c50f295b5d797bd157b529962e1974ea6076290cc5ddd32", 27896, 0),
        new("Data/ArteaSignatureItems.rb", "2af548465ef59fd59a0a54205bbdb53736f9f564efc6ee40cac7c6b25249d969", 10543, 0),
        new("Data/ArteaSkySeal.rb", "0352b7bbab58750345fdcf788417d93de914b9f81b145bbab0693b90049eed3a", 24956, 0),
        new("Data/ArteaSnowSummit.rb", "3f907e52723a3b222d1d151c72144648476d5b6b88fe607af9864c99b4017c6e", 3566, 0),
        new("Data/ArteaStreets.rb", "1e9c60fc5a9e7a6e5b602fa7db6357fed4b25d5cafaaf55127334506798622f2", 10841, 0),
        new("Data/ArteaSupplies.rb", "a5b86d21e23c28e7e47c3cc9d98d36c3224a82f02780d463e61093825ddf1071", 47621, 0),
        new("Data/ArteaTournament.rb", "3b65b82ef425aaa2c42ced2a0301e2fd0334ef01336414e4fe9287aabcdadb47", 42800, 0),
        new("Data/ArteaTownAtlas.rb", "517fcfd1e66dae23e4c0102590b47b350731c9d76663e9ec836b447d5de2c73a", 14742, 0),
        new("Data/ArteaTrailEdges.rb", "fb2f4d2d5ac4be11ecf1c012d90cc6651a4bae05d56266ce0eb44b4a7132000d", 12904, 0),
        new("Data/ArteaTrainerAI.rb", "695f430aee9c91e7b99aa3dfd89c6ef218aafaeb5260be77869d904c3f2f1d9a", 48682, 0),
        new("Data/ArteaTrainerCoverage.rb", "96bbe25cf9800bb0ccc05675f70f4f970f77ec026d1fc9e82f4031938c9bea82", 17705, 0),
        new("Data/ArteaWayfinding.rb", "ec6f1fad06c09a09258452b4a74b1988e31b113b3ddfb05b989e17dec9c40ad6", 6935, 0),
        new("Data/Scripts.rxdata", "e824f301d78509fddae43dd9ba582c6066dd77e5bf774f97492a8c4149603173", 1080055, 0)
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
            if (GameFiles.Any(g => string.Equals(g.Path,e.Path,StringComparison.OrdinalIgnoreCase)) ||
                e.Path.EndsWith(".rb",StringComparison.OrdinalIgnoreCase) || !seen.Add(Target(e.Path)) || e.Size is < 0 or > 268435456 || e.Release < 1 || e.Release > index.Revision ||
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
        if (index.Revision < 15) throw new InvalidDataException("1.0.15 게임 데이터가 아직 준비되지 않았습니다. 잠시 후 다시 확인해 주세요.");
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
