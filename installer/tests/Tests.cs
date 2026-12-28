// The installer without a TV: the answers of its tool are played back, the window is driven and drawn off screen.
// Usage: dotnet run --project installer/tests -- <folder for the pictures>
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using StremioInstaller;

static class Tests
{
    static int run, failed;
    static void Eq<T>(T got, T want, string what) { run++; if (!EqualityComparer<T>.Default.Equals(got, want)) { failed++; Console.WriteLine($"FAIL {what}: got {got}, want {want}"); } }

    sealed class Played : ITool
    {
        public readonly List<string> Calls = new();
        public Func<string, (int, string, string[])> Answer = _ => (1, "", Array.Empty<string>());
        public TaskCompletionSource? Hold;
        public async Task<ToolResult> Run(IReadOnlyList<string> args, Action<string>? step, CancellationToken ct)
        {
            Calls.Add(string.Join(' ', args));
            var (code, json, lines) = Answer(args[0]);
            foreach (var l in lines) step?.Invoke(l);
            if (args[0] == "install" && Hold is { } h) await h.Task;
            return new ToolResult(code, Tool.Parse(json), lines.LastOrDefault() ?? "");
        }
    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseSkia().WithInterFont().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });

    const string Tv = "{\"ip\":\"192.168.0.42\",\"name\":\"TV da Sala\",\"model\":\"QN55\",\"ready\":READY,\"problem\":PROBLEM,\"notReadyReason\":\"reason\"}";
    static string Scan(params string[] tvs) => "{\"ok\":true,\"localIp\":\"192.168.0.10\",\"tvs\":[" + string.Join(",", tvs) + "]}";
    static string One(string? problem) => Tv.Replace("READY", problem is null ? "true" : "false").Replace("PROBLEM", problem is null ? "null" : $"\"{problem}\"");

    static async Task<int> Main(string[] args)
    {
        Words.Portuguese = true;
        Pure();
        var dir = Directory.CreateDirectory(args.Length > 0 ? args[0] : "shots").FullName;
        using var session = HeadlessUnitTestSession.StartNew(typeof(Tests));
        await session.Dispatch(async () => { await Windows(dir); return 0; }, CancellationToken.None);
        Console.WriteLine($"{(failed == 0 ? "PASS" : "FAILED")} {run - failed} of {run}");
        return failed == 0 ? 0 : 1;
    }

    static void Pure()
    {
        foreach (var ok in new[] { "192.168.0.10", " 10.0.0.2 " }) Eq(Words.IsTvAddress(ok), true, ok);
        foreach (var no in new[] { "", "192.168.0", "192.168.0.256", "127.0.0.1", "0.1.2.3", "a.b.c.d", "1.2.3.4.5", "--tv", "255.255.255.255" }) Eq(Words.IsTvAddress(no), false, "not an address: " + no);
        Eq(Words.Step("Installing on TV… 60%")?.Percent, 60, "the percentage");
        Eq(Words.Step("https://account.samsung.com/x?state=1"), null, "an address is never shown as a step");
        Eq(Words.Step("A Samsung account sign-in is needed to create the signing certificate.")!.Value.Text.Contains("conta Samsung"), true, "the sign-in");
        Eq(Words.NotReady(null, "1.2.3.4"), null, "ready");
        Eq(Words.NotReady("DeveloperModeOff", "192.168.0.10")!.Text.Contains("192.168.0.10"), true, "the number to type is in the text");
        Eq(Words.Failed("The TV already has Stremio and only a remove-and-reinstall would get the new copy on; Rerun with --allow-remove to allow it.").Remedy, Remedy.EraseAndInstall, "erasing is only offered");
        Eq(Words.Failed("Not enough free space on the TV [116].").Text.Contains("sem espaço"), true, "no room");
        Eq(Words.Failed("something new").Remedy, Remedy.None, "an unknown error");
        Eq(Words.Newer("1.1", "1.0"), true, "newer"); Eq(Words.Newer("v1.0", "1.1"), false, "older"); Eq(Words.Newer("1.10", "1.9"), true, "1.10 after 1.9"); Eq(Words.Newer("x", "1.0"), false, "no number");
        string Rel(string url, string digest) => "{\"tag_name\":\"v1.2\",\"assets\":[{\"name\":\"Stremio-Tizen.tpk\",\"browser_download_url\":\"" + url + "\",\"digest\":\"" + digest + "\"}]}";
        Eq(Package.Release(Rel("https://github.com/danillovsky/stremio-tizen/releases/download/v1.2/Stremio-Tizen.tpk", "sha256:ab"))?.Version, "1.2", "a release");
        Eq(Package.Release(Rel("https://example.com/Stremio-Tizen.tpk", "sha256:ab")), null, "another place");
        Eq(Package.Release(Rel("https://github.com/danillovsky/stremio-tizen/x", "")), null, "no checksum");
        Eq(Package.Release("{\"message\":\"rate limit\"}"), null, "no release"); Eq(Package.Release("<html>"), null, "not JSON");
        Eq(Tool.Parse("noise {\"ok\":true}").HasValue, true, "the answer"); Eq(Tool.Parse("").HasValue, false, "no answer");
    }

    static T Field<T>(MainWindow w, string name) => (T)typeof(MainWindow).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(w)!;
    static string Said(MainWindow w) => Field<TextBlock>(w, "message").Text ?? "";

    static MainWindow Open(Played tool)
    {
        var w = new MainWindow(tool, new Package("/x/Stremio-Tizen.tpk", "1.1"), "192.168.0.10"); w.Show(); return w;
    }
    static void Shot(MainWindow w, string dir, string name)
    {
        for (int i = 0; i < 4; i++) { Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); }   // (the drawing runs a frame behind)
        var frame = w.CaptureRenderedFrame(); Eq(frame is not null, true, "a picture: " + name); frame?.Save(Path.Combine(dir, name + ".png"));
    }

    static async Task Windows(string dir)
    {
        // a ready TV is found and filled in; the install runs with its address and never erases by itself
        var tool = new Played { Answer = c => c switch { "scan" => (0, Scan(One(null)), Array.Empty<string>()), "tv" => (0, "{\"ok\":true,\"localIp\":\"192.168.0.10\",\"tv\":" + One(null) + "}", Array.Empty<string>()), _ => (0, "{\"ok\":true,\"launched\":true}", new[] { "Reading…", "Installing on TV… 60%" }) } };
        var w = Open(tool); await w.Begin(false);
        Eq(Field<TextBox>(w, "address").Text, "192.168.0.42", "the address filled in"); Eq(Field<Button>(w, "install").IsEnabled, true, "Install ready");
        Shot(w, dir, "1-pronto");
        tool.Hold = new(); var going = w.Install(false, false); Dispatcher.UIThread.RunJobs();
        Eq(Field<ProgressBar>(w, "bar").Value, 60d, "the bar"); Eq(Field<Button>(w, "install").IsEnabled, false, "no second install meanwhile");
        Shot(w, dir, "2-enviando"); tool.Hold.SetResult(); await going;
        Eq(Said(w).StartsWith("Pronto!"), true, "done"); Shot(w, dir, "3-concluido");
        Eq(tool.Calls[^1], "install /x/Stremio-Tizen.tpk --tv 192.168.0.42 --json --launch --samsung-cert --login-timeout 600", "the install's words"); w.Close();

        // Developer mode off: stops before the install, says what to do
        tool = new Played { Answer = c => c == "scan" ? (0, Scan(One("DeveloperModeOff")), Array.Empty<string>()) : (0, "{\"ok\":true,\"localIp\":\"192.168.0.10\",\"tv\":" + One("DeveloperModeOff") + "}", Array.Empty<string>()) };
        w = Open(tool); await w.Begin(false); await w.Install(false, false);
        Eq(tool.Calls.Any(c => c.StartsWith("install")), false, "nothing installed"); Eq(Said(w).Contains("12345"), true, "how to turn it on"); Shot(w, dir, "4-modo-desligado");
        w.Close();

        // no TV found, then a wrong address typed
        tool = new Played { Answer = c => c == "scan" ? (0, Scan(), Array.Empty<string>()) : (1, "{\"ok\":false,\"error\":\"No Samsung TV answers at 192.168.0.9 (nothing on port 8001 or 26101).\"}", Array.Empty<string>()) };
        w = Open(tool); await w.Begin(false); Eq(Field<Button>(w, "install").IsEnabled, false, "no address, no Install");
        Shot(w, dir, "5-sem-tv"); Field<TextBox>(w, "address").Text = "192.168.0.9"; Dispatcher.UIThread.RunJobs(); await w.Install(false, false);
        Eq(Said(w).Contains("Nenhuma TV Samsung respondeu"), true, "no answer at the address"); Shot(w, dir, "6-ip-errado"); w.Close();

        // the Samsung sign-in is waited for, and its page can be opened again
        tool = new Played { Hold = new(), Answer = c => c switch { "scan" => (0, Scan(One(null)), Array.Empty<string>()), "tv" => (0, "{\"tv\":" + One(null) + "}", Array.Empty<string>()), _ => (0, "{\"ok\":true,\"launched\":false}", new[] { "A Samsung account sign-in is needed to create the signing certificate.", "Opening the browser; sign in there, then come back here.", "https://account.samsung.com/x" }) } };
        w = Open(tool); await w.Begin(false); going = w.Install(false, false); Dispatcher.UIThread.RunJobs();
        Eq(Field<Button>(w, "openPage").IsVisible, true, "the page again"); Eq(Said(w).Contains("conta Samsung"), true, "the sign-in asked"); Shot(w, dir, "7-login"); tool.Hold!.SetResult(); await going; w.Close();

        // an older copy signed elsewhere: erased only after the button
        tool = new Played { Answer = c => c switch { "scan" => (0, Scan(One(null)), Array.Empty<string>()), "tv" => (0, "{\"tv\":" + One(null) + "}", Array.Empty<string>()), _ => (3, "{\"ok\":false,\"error\":\"The TV already has Stremio-Tizen and only a remove-and-reinstall would get the new copy on. Rerun with --allow-remove to allow it.\"}", Array.Empty<string>()) } };
        w = Open(tool); await w.Begin(false); await w.Install(false, false);
        Eq(tool.Calls.Any(c => c.Contains("--allow-remove")), false, "nothing erased unasked"); Eq(Field<Button>(w, "remedy").IsVisible, true, "the choice shown"); Shot(w, dir, "8-versao-antiga"); w.Close();

        // files missing
        w = new MainWindow(null, null, null); w.Show(); await w.Begin(false); Eq(Said(w).Contains("Faltam arquivos"), true, "missing files"); w.Close();

        // two TVs, in English
        Words.Portuguese = false;
        tool = new Played { Answer = _ => (0, Scan(One("IpMismatch"), One(null).Replace("0.42", "0.43").Replace("Sala", "Quarto")), Array.Empty<string>()) };
        w = Open(tool); await w.Begin(false); Eq(Field<TextBox>(w, "address").Text, "192.168.0.43", "the ready one first"); Shot(w, dir, "9-english-two"); w.Close();
    }
}
