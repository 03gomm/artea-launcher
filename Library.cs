using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

static class Library
{
    internal static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ArteaLibrary");
    internal static readonly string Runtime = Path.Combine(Root, "runtime");
    static readonly string Game = Path.Combine(Runtime, "Game.exe");
    static readonly string VersionFile = Path.Combine(Root, "logic.version");
    static readonly string Reports = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Artea - Marmo");
    internal static bool Ready => File.Exists(Game);
    internal record Catalog(Dictionary<string,string> Base104, Dictionary<string,string> Base105, Dictionary<string,string> Base106, Dictionary<string,string> Residents, Dictionary<string,string> Pwt, Dictionary<string,string> Field107, Dictionary<string,string> World108, Dictionary<string,string> Trainer109, Dictionary<string,string>[] StreetBuilds, Dictionary<string,string> Update111, Dictionary<string,string> Fix111, Dictionary<string,string> Update112, Dictionary<string,string> Update113, Dictionary<string,string> Update114, Dictionary<string,string> Update115);
    internal static readonly Catalog Compat = JsonSerializer.Deserialize<Catalog>(App.Resource("compatibility"))!;
    static string Key(string name) => Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(name)));
    internal static string Hash(string path)
    {
        using var file = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(file));
    }

    internal static void Import(string path, IProgress<string> report)
    {
        if (Ready) throw new IOException("이미 연결한 게임입니다.");
        string stage = Path.Combine(Root, "import-" + Guid.NewGuid().ToString("N"));
        using var gzip = new GZipStream(App.Resource("inventory"), CompressionMode.Decompress);
        var original = JsonSerializer.Deserialize<Dictionary<string, string>>(gzip)!;
        // Never accept arbitrary mixtures of individual versions. A complete manifest must match.
        var current = new Dictionary<string,string>(original);
        foreach (var (key,hash) in Compat.Base104) current[key]=hash;
        var patched = new Dictionary<string,string>(current);
        foreach (var (key,hash) in Compat.Base105) patched[key]=hash;
        var latest = new Dictionary<string,string>(patched);
        foreach (var (key,hash) in Compat.Base106) latest[key]=hash;
        var residents = new Dictionary<string,string>(latest);
        foreach (var (key,hash) in Compat.Residents) residents[key]=hash;
        var pwt = new Dictionary<string,string>(residents);
        foreach (var (key,hash) in Compat.Pwt) pwt[key]=hash;
        var field = new Dictionary<string,string>(pwt);
        foreach (var (key,hash) in Compat.Field107) field[key]=hash;
        var world = new Dictionary<string,string>(field);
        foreach (var (key,hash) in Compat.World108) world[key]=hash;
        var trainers = new Dictionary<string,string>(world);
        foreach (var (key,hash) in Compat.Trainer109) trainers[key]=hash;
        // Each preview and the full release is an independent delta from game 1.0.9.
        var streets = Compat.StreetBuilds.Select(delta => {
            var build = new Dictionary<string,string>(trainers);
            foreach (var (key, hash) in delta) build[key] = hash;
            return build;
        }).ToArray();
        var release111 = new Dictionary<string,string>(streets[^1]);
        foreach (var (key, hash) in Compat.Update111) release111[key] = hash;
        var hotfix = new Dictionary<string,string>(release111);
        foreach (var (key, hash) in Compat.Fix111) hotfix[key] = hash;
        var release112 = new Dictionary<string,string>(hotfix);
        foreach (var (key, hash) in Compat.Update112) release112[key] = hash;
        var release113 = new Dictionary<string,string>(release112);
        foreach (var (key, hash) in Compat.Update113) release113[key] = hash;
        var release114 = new Dictionary<string,string>(release113);
        foreach (var (key, hash) in Compat.Update114) release114[key] = hash;
        var finalBuild = new Dictionary<string,string>(release114);
        foreach (var (key, hash) in Compat.Update115) finalBuild[key] = hash;
        var possible = new List<Dictionary<string,string>> {original,current,patched,latest,residents,pwt,field,world,trainers};
        possible.AddRange(streets);
        possible.Add(release111);
        possible.Add(hotfix);
        possible.Add(release112);
        possible.Add(release113);
        possible.Add(release114);
        possible.Add(finalBuild);
        var seen = new HashSet<string>();
        using var zip = path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) ? ZipFile.OpenRead(path) : null;
        string folder = Path.GetDirectoryName(Path.GetFullPath(path))!;
        if (zip == null && !Path.GetFileName(path).Equals("Game.exe", StringComparison.OrdinalIgnoreCase))
            throw new IOException("배포 ZIP 또는 Game.exe를 선택해주세요.");
        string prefix = zip?.GetEntry("Artea/Game.exe") == null ? "" : "Artea/";
        Directory.CreateDirectory(stage);
        try
        {
            int i = 0;
            byte[] buffer = new byte[65536];
            IEnumerable<string> candidates = zip != null ?
                zip.Entries.Where(e => e.FullName.StartsWith(prefix, StringComparison.Ordinal)).Select(e => e.FullName[prefix.Length..]) :
                Directory.EnumerateFiles(folder, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint })
                .Select(f => Path.GetRelativePath(folder,f).Replace('\\','/'));
            foreach (var name in candidates)
            {
                string key=Key(name);
                if (!finalBuild.ContainsKey(key)) continue;
                if (!seen.Add(key)) throw new InvalidDataException("배포본에 중복된 파일이 있습니다. " + name);
                if ((i++ % 100) == 0) report.Report($"본편 확인 중   {100 * i / finalBuild.Count}%");
                var target = Path.Combine(stage, name);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using var input = zip == null ? File.OpenRead(Path.Combine(folder, name)) :
                    zip.GetEntry(prefix + name)?.Open() ?? throw new IOException("배포본에서 찾을 수 없습니다. " + name);
                using var output = File.Create(target);
                using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                int n;
                while ((n = input.Read(buffer)) != 0)
                {
                    if (output.Length + n > 268435456) throw new InvalidDataException(name);
                    output.Write(buffer, 0, n);
                    hash.AppendData(buffer, 0, n);
                }
                var digest=Convert.ToHexString(hash.GetHashAndReset());
                possible.RemoveAll(m => !m.TryGetValue(key,out var expected) || !digest.Equals(expected,StringComparison.OrdinalIgnoreCase));
                if (possible.Count==0) throw new InvalidDataException("본편과 패치 버전이 맞지 않습니다. " + name);
            }
            if (!possible.Any(m=>m.Count==seen.Count)) throw new IOException("본편 파일이 누락됐습니다. 전체 배포 ZIP이나 압축을 푼 폴더의 Game.exe를 선택해 주세요.");
            // A new directory can briefly be busy just after a large import.
            // Only retry sharing/lock errors and transient access-denied on Windows.
            for (int attempt = 0; ; attempt++)
            {
                try { Directory.Move(stage, Runtime); break; }
                catch (IOException ex) when (attempt < 6 && (ex.HResult & 0xffff) is 5 or 32 or 33
                    && Directory.Exists(stage) && !Directory.Exists(Runtime))
                {
                    App.Log($"import busy, retry {attempt + 1}");
                    Thread.Sleep(100 << attempt);
                }
            }
            App.Log($"verified {seen.Count} base files");
        }
        finally { if (Directory.Exists(stage)) Directory.Delete(stage, true); }
    }

    internal static void EnsureIdle()
    {
        foreach (var p in Process.GetProcessesByName("Game"))
        {
            using (p)
            {
                try
                {
                    if (string.Equals(p.MainModule?.FileName, Game, StringComparison.OrdinalIgnoreCase))
                        throw new IOException("먼저 실행 중인 알테어를 종료해 주세요.");
                }
                catch (InvalidOperationException) { }
                catch (System.ComponentModel.Win32Exception) { }
            }
        }
    }

    internal static int BackupReports(string backup)
    {
        int backups = 0;
        foreach (string folder in new[]{ Reports, Runtime })
        foreach (string name in new[]{ "Game.rxdata", "Game.rxdata.bak" })
        {
            string path = Path.Combine(folder, name);
            if (!File.Exists(path)) continue;
            File.Copy(path, Path.Combine(backup, Path.GetFileName(folder) + "-" + name));
            backups++;
        }
        return backups;
    }

    internal static void Sync()
    {
        if (!Ready) return;
        EnsureIdle();
        AssetUpdates.Recover();
        string? old = File.Exists(VersionFile) ? File.ReadAllText(VersionFile) : null;
        if (Version.TryParse(old, out var installed) && installed > Version.Parse(App.Version))
            throw new IOException("더 최신 버전의 런처로 시작해 주세요.");
        if (old != App.Version)
        {
            File.WriteAllText(VersionFile + ".new", App.Version);
            File.Move(VersionFile + ".new", VersionFile, true);
        }
    }

    internal static void Play()
    {
        if (!Ready) throw new IOException("게임을 먼저 연결해 주세요.");
        Sync();
        using var process = Process.Start(new ProcessStartInfo(Game) { WorkingDirectory = Runtime, UseShellExecute = false })
            ?? throw new IOException("게임을 열지 못했습니다.");
        process.WaitForExit();
        App.Log("game exit " + process.ExitCode);
        if (process.ExitCode != 0) throw new IOException("게임이 정상 종료되지 않았습니다.");
    }
}
