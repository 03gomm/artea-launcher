using System.Reflection;
using Velopack;

static class App
{
    internal static readonly string Version = Assembly.GetExecutingAssembly().GetName().Version!.ToString(3);
    internal static Stream Resource(string name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(name)!;
    static readonly object LogLock = new();
    internal static void Log(string message)
    {
        lock (LogLock)
            File.AppendAllText(Path.Combine(Library.Root, "launcher.log"), $"{DateTime.Now:s} {message}\r\n");
    }

    internal static async Task Update(IProgress<string> report, bool restartUi)
    {
        var manager = new UpdateManager(new GitHubFeed());
        if (!manager.IsInstalled) throw new IOException("자동 업데이트에는 설치본이 필요합니다.");
        report.Report("업데이트를 확인하고 있습니다.");
        var update = await manager.CheckForUpdatesAsync();
        if (update == null) { Log("up to date"); await AssetUpdates.Check(report); return; }
        Log("update " + update.TargetFullRelease.Version);
        await manager.DownloadUpdatesAsync(update, p => report.Report($"변경분 받는 중   {p}%"));
        Log("apply " + update.TargetFullRelease.Version);
        manager.ApplyUpdatesAndRestart(update.TargetFullRelease, restartUi ? ["--updated"] : ["--sync"]);
    }

    [STAThread]
    static int Main(string[] args)
    {
        VelopackApp.Build().SetAutoApplyOnStartup(false).Run();
        Directory.CreateDirectory(Library.Root);
        using var mutex = new Mutex(false, @"Local\ArteaDesktop.Library");
        try
        {
            try { if (!mutex.WaitOne(0)) return 2; } catch (AbandonedMutexException) { }
            Log("launcher " + Version + " " + (args.FirstOrDefault() ?? "ui"));
            var report = new Progress<string>();
            switch (args)
            {
                case ["--import", var path]: Library.Import(path, report); Library.Sync(); AssetUpdates.Check(report).GetAwaiter().GetResult(); break;
                case ["--play"]: Library.Play(); break;
                case ["--update"]: Update(report, false).GetAwaiter().GetResult(); break;
                case ["--sync"]: Library.Sync(); AssetUpdates.Check(report).GetAwaiter().GetResult(); break;
                case ["--verify", var file]: GitHubFeed.Verify(File.ReadAllBytes(file)); break;
                default:
                    ApplicationConfiguration.Initialize();
                    Application.Run(new Launcher());
                    break;
            }
            return 0;
        }
        catch (Exception e) { Log(e.ToString()); return 1; }
    }
}

sealed class Launcher : Form
{
    readonly Label status = new() { AutoEllipsis = true, ForeColor = Color.Gainsboro };
    readonly Button play = new() { BackColor = Color.White, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat };
    bool busy;
    public Launcher()
    {
        Text = "알테어";
        Font = new Font("Malgun Gothic", 10);
        BackColor = Color.FromArgb(15,14,16);
        ForeColor = Color.White;
        ClientSize = new Size(528, 338);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        var gold = Color.FromArgb(234,196,129);
        Controls.Add(new Label { Text="ARTEA    /    알테어지방", ForeColor=gold, Bounds=new(32,30,315,26) });
        Controls.Add(new Label { Text="알테어", Font=new Font(Font.FontFamily,28,FontStyle.Bold), Bounds=new(28,65,260,61) });
        Controls.Add(new Label { Text="WINDOWS   /   x64", TextAlign=ContentAlignment.TopRight, ForeColor=Color.Silver, Bounds=new(315,30,181,28) });
        status.Bounds = new(32,148,464,56);
        play.Bounds = new(32,210,464,54);
        play.Font = new Font(Font, FontStyle.Bold);
        Controls.AddRange([status, play,
            new Label { Text="made by 김든든", ForeColor=Color.Silver, Bounds=new(32,289,250,27) },
            new Label { Text="런처 " + App.Version, ForeColor=gold, TextAlign=ContentAlignment.TopRight, Bounds=new(337,289,159,27) }]);
        Shown += async (_,_) => await Run(async report => {
            await Task.Run(Library.Sync);
            try { await Task.Run(() => App.Update(report, true)); }
            catch (Exception ex) { App.Log(ex.ToString()); return "업데이트 실패 · 기존 버전을 유지합니다. 반복되면 최신 설치본을 확인해 주세요."; }
            return Library.Ready ? "게임 시작을 누르고 타이틀에서 이어하기를 선택하세요." : "전체 본편 ZIP 또는 압축을 푼 폴더의 Game.exe를 선택하세요.";
        });
        play.Click += async (_,_) => await Run(async report => {
            if (!Library.Ready)
            {
                using var dialog = new OpenFileDialog { Filter = "알테어 본편|*.zip;Game.exe", Title = "알테어 전체 ZIP 또는 Game.exe 선택" };
                if (dialog.ShowDialog(this) != DialogResult.OK) return "게임 연결을 취소했습니다.";
                await Task.Run(() => { Library.Import(dialog.FileName, report); Library.Sync(); });
                try { await Task.Run(() => AssetUpdates.Check(report)); }
                catch (Exception ex) { App.Log(ex.ToString()); return "게임 연결 완료 · 에셋 업데이트는 다음 실행 때 다시 시도합니다."; }
                return "게임 시작을 누르고 타이틀에서 이어하기를 선택하세요.";
            }
            status.Text = "알테어 실행 중";
            await Task.Run(Library.Play);
            return "게임을 종료했습니다.";
        });
        FormClosing += (_,e) => { if (busy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true; };
    }
    async Task Run(Func<IProgress<string>, Task<string>> operation)
    {
        busy = true;
        play.Enabled = false;
        try { status.Text = await operation(new Progress<string>(text => { if (busy) status.Text = text; })); }
        catch (Exception ex) { App.Log(ex.ToString()); status.Text = ex.Message; }
        finally { busy = false; play.Text = Library.Ready ? "게임 시작" : "기존 게임 연결"; play.Enabled = true; }
    }
}
