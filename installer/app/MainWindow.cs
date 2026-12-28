// The one window: get the TV ready, its address, Install.
using System.Diagnostics;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using static StremioInstaller.Words;

namespace StremioInstaller;

public sealed class MainWindow : Window
{
    static readonly IBrush White = Brushes.White, Soft = new SolidColorBrush(Color.Parse("#B9B6D3")), Card = new SolidColorBrush(Color.Parse("#14FFFFFF")),
        Purple = new SolidColorBrush(Color.Parse("#7B5BF5")), Good = new SolidColorBrush(Color.Parse("#7EE2A8")), Bad = new SolidColorBrush(Color.Parse("#FFB4A6"));

    readonly ITool? tool;
    Package? package;
    string? computer;
    readonly CancellationTokenSource closing = new();
    string? signInPage, details;
    bool busy, busyInstall;

    readonly TextBlock appLine = Text("", 14, Soft), computerIp = Text("", 26, White, FontWeight.Bold), searchLine = Text("", 14, Soft), message = Text("", 15, White, FontWeight.Medium), detailText = Text("", 12, Soft);
    readonly WrapPanel found = new() { IsVisible = false, Margin = new Thickness(0, 10, 0, 0) };
    readonly TextBox address = new() { Watermark = T("IP da TV", "The TV's IP"), FontSize = 20, Width = 220, Height = 46, MaxLength = 15, VerticalContentAlignment = VerticalAlignment.Center, CornerRadius = new CornerRadius(10) };
    readonly Button search, install, remedy, openPage, showDetails;
    readonly ProgressBar bar = new() { Height = 6, Minimum = 0, Maximum = 100, Foreground = Purple, CornerRadius = new CornerRadius(3), IsVisible = false, Margin = new Thickness(0, 14, 0, 0) };
    Remedy offered;

    public MainWindow(ITool? tool, Package? bundled, string? computer)
    {
        this.tool = tool; package = bundled; this.computer = computer;
        Title = T("Instalador Stremio TV", "Stremio TV Installer");
        Width = 760; Height = 800; MinWidth = 640; MinHeight = 560;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = new LinearGradientBrush { StartPoint = new RelativePoint(0, 1, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative), GradientStops = { new GradientStop(Color.Parse("#0C0B11"), 0), new GradientStop(Color.Parse("#2A2458"), 1) } };
        Bitmap? icon = null;
        try { using var s = AssetLoader.Open(new Uri("avares://StremioInstaller/icon.png")); icon = new Bitmap(s); Icon = new WindowIcon(icon); } catch { }

        search = Button(T("Procurar TV", "Find TV"), Card, async () => await Search());
        install = Button(T("Instalar", "Install"), Purple, async () => await Install(false, false));
        install.FontSize = 18; install.Height = 54; install.HorizontalAlignment = HorizontalAlignment.Stretch; install.HorizontalContentAlignment = HorizontalAlignment.Center;
        remedy = Button("", Card, async () => { var r = offered; await Install(r == Remedy.Anyway, r == Remedy.EraseAndInstall); });
        openPage = Button(T("Abrir a página de login de novo", "Open the sign-in page again"), Card, () => { if (signInPage is { } u) Open(u); return Task.CompletedTask; });
        showDetails = Button(T("Ver detalhes", "Show details"), Card, () => { detailText.IsVisible = !detailText.IsVisible; return Task.CompletedTask; });
        remedy.IsVisible = openPage.IsVisible = showDetails.IsVisible = detailText.IsVisible = message.IsVisible = false;
        address.KeyDown += async (_, e) => { if (e.Key == Key.Enter) await Install(false, false); };
        address.TextChanged += (_, _) => Refresh();

        var title = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 3, Children = { Text(T("Stremio para TV Samsung", "Stremio for Samsung TV"), 24, White, FontWeight.Bold), appLine } };
        var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16 };
        if (icon is not null) head.Children.Add(new Border { Width = 60, Height = 60, CornerRadius = new CornerRadius(14), ClipToBounds = true, Child = new Image { Source = icon } });
        head.Children.Add(title);

        var steps = new StackPanel { Spacing = 7, Children = {
            Line(T("Na TV, abra ", "On the TV, open "), T("Apps", "Apps"), T(" e digite ", " and type "), "12345", T(" no controle.", " on the remote.")),
            Line(T("Ligue o ", "Turn on "), "Developer mode", T(" e, em Host PC IP, coloque este número (é o IP deste computador):", " and enter this number as Host PC IP (it is this computer's IP):")),
            computerIp,
            Line(T("Reinicie a TV: ", "Restart the TV: "), T("segure o botão de ligar", "hold the power button"), T(" até ela apagar e acender de novo.", " until it turns off and on again.")),
            Text(T("Não apareceu nada ao digitar 12345? Entre antes em App Settings (Configurações de apps), dentro de Apps.", "Nothing shows after typing 12345? First open App Settings, inside Apps."), 13, Soft) } };

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Children = { address, search } };
        var tv = new StackPanel { Spacing = 10, Children = {
            Text(T("O programa procura a TV sozinho. Se ela não aparecer, digite o IP, que fica na TV em Configurações > Geral > Rede > Status da rede > Configurações de IP.",
                   "The program looks for the TV by itself. If it does not show up, type its IP: on the TV, Settings > General > Network > Network Status > IP Settings."), 14, Soft),
            row, searchLine, found } };

        var actions = new WrapPanel { Children = { remedy, openPage, showDetails } };
        foreach (var b in new[] { remedy, openPage, showDetails }) b.Margin = new Thickness(0, 12, 10, 0);
        var body = new StackPanel { Margin = new Thickness(34, 30), Spacing = 18, Children = {
            head,
            Section("1", T("Prepare a TV (só na primeira vez)", "Get the TV ready (first time only)"), steps),
            Section("2", T("IP da TV", "The TV's IP"), tv),
            new StackPanel { Children = { install, bar, new Border { Height = 14 }, message, actions, detailText } } } };
        Content = new ScrollViewer { Content = body };
        Closed += (_, _) => closing.Cancel();
        Opened += (_, _) =>
        {   // a low screen (a small laptop): the window fits it, and scrolls
            if (Screens.ScreenFromWindow(this) is not { } screen) return;
            double room = screen.WorkingArea.Height / screen.Scaling - 40;
            if (room > 0 && room < Height) { Height = Math.Max(MinHeight, room); Position = new PixelPoint(Position.X, screen.WorkingArea.Y + 4); }
        };
        Refresh();
    }

    // at the start: the newest app, and a first look for the TV
    public async Task Begin(bool lookOnline)
    {
        if (tool is null || (package is null && !lookOnline)) { Say(T("Faltam arquivos do instalador. Baixe de novo e extraia tudo antes de abrir.", "Files of the installer are missing. Download it again and extract everything before opening it."), Bad); Refresh(); return; }
        var newest = lookOnline ? Package.Newest(package, closing.Token) : Task.FromResult(package);
        await Search();
        try { package = await newest; } catch (OperationCanceledException) { return; }
        if (package is null) Say(T("Não deu para baixar o app. Confira a internet deste computador e abra o instalador de novo.", "The app could not be downloaded. Check this computer's internet and open the installer again."), Bad);
        Refresh();
    }

    void Refresh()
    {
        appLine.Text = package is null ? T("Buscando a versão mais nova…", "Getting the newest version…") : T($"✓  Versão {package.Version} já selecionada", $"✓  Version {package.Version} already selected");
        computerIp.Text = computer ?? T("(sem rede: conecte este computador)", "(no network: connect this computer)");
        install.IsEnabled = !busy && tool is not null && package is not null && IsTvAddress(address.Text);
        search.IsEnabled = !busy && tool is not null; address.IsEnabled = !busyInstall; remedy.IsEnabled = !busy;
    }

    public async Task Search()
    {
        if (tool is null || busy) return;
        busy = true; found.Children.Clear(); found.IsVisible = false; searchLine.Text = T("Procurando a TV na rede…", "Looking for the TV on the network…"); Refresh();
        try
        {
            var r = await tool.Run(new[] { "scan", "--json" }, null, closing.Token);
            computer = ToolResult.Str(r.Json, "localIp") ?? computer;
            var tvs = ToolResult.Get(r.Json, "tvs") is { ValueKind: JsonValueKind.Array } list ? list.EnumerateArray().ToList() : new();
            if (tvs.Count == 0)
                searchLine.Text = ToolResult.Bool(r.Json, "blockedByOs")
                    ? T("O computador bloqueou a busca. Permita o acesso à rede local para este programa nos ajustes de privacidade e procure de novo.", "The computer blocked the search. Allow this program to use the local network in the privacy settings, then search again.")
                    : T("Nenhuma TV encontrada. Ela está ligada e na mesma rede? Você também pode digitar o IP.", "No TV found. Is it on, and on the same network? You can also type its IP.");
            else
            {
                var first = tvs.Where(t => ToolResult.Bool(t, "ready")).Append(tvs[0]).First();
                if (string.IsNullOrWhiteSpace(address.Text)) address.Text = ToolResult.Str(first, "ip");
                searchLine.Text = tvs.Count == 1 ? Describe(tvs[0]) : T("Encontrei mais de uma TV. Clique na que você quer:", "More than one TV found. Click the one you want:");
                found.IsVisible = tvs.Count > 1;
                if (tvs.Count > 1)
                    foreach (var t in tvs)
                    {
                        var ip = ToolResult.Str(t, "ip"); var b = Button(Describe(t), Card, () => { address.Text = ip; return Task.CompletedTask; });
                        b.Margin = new Thickness(0, 0, 10, 10); found.Children.Add(b);
                    }
            }
        }
        catch (OperationCanceledException) { return; }
        catch (Exception) { searchLine.Text = T("A busca falhou. Digite o IP da TV.", "The search failed. Type the TV's IP."); }
        finally { busy = false; Refresh(); }
    }

    static string Describe(JsonElement tv)
    {
        var name = ToolResult.Str(tv, "name") ?? ToolResult.Str(tv, "model") ?? "TV Samsung";
        return $"{name}  ·  {ToolResult.Str(tv, "ip")}  ·  " + (ToolResult.Bool(tv, "ready") ? T("pronta para instalar", "ready to install") : T("falta o passo 1", "step 1 is missing"));
    }

    public async Task Install(bool anyway, bool erase)
    {
        if (tool is null || package is null || busy || !IsTvAddress(address.Text)) return;
        var ip = address.Text!.Trim();
        busy = busyInstall = true; signInPage = details = null; offered = Remedy.None;
        remedy.IsVisible = openPage.IsVisible = showDetails.IsVisible = detailText.IsVisible = false;
        bar.IsVisible = bar.IsIndeterminate = true; Say(T("Conversando com a TV…", "Talking to the TV…"), White); Refresh();
        try
        {
            var state = await tool.Run(new[] { "tv", ip, "--json" }, null, closing.Token);
            computer = ToolResult.Str(state.Json, "localIp") ?? computer;
            if (state.Code != 0) { Stop(Failed(state.Error), state.Error); return; }
            var tv = ToolResult.Get(state.Json, "tv");
            if (!anyway && !erase && NotReady(ToolResult.Str(tv, "problem"), computer) is { } trouble) { Stop(trouble, ToolResult.Str(tv, "notReadyReason")); return; }

            var args = new List<string> { "install", package.File, "--tv", ip, "--json", "--launch", "--samsung-cert", "--login-timeout", "600" };
            if (anyway) args.Add("--yes");
            if (erase) args.AddRange(new[] { "--allow-remove", "--yes" });
            var result = await tool.Run(args, line => Dispatcher.UIThread.Post(() => Show(line)), closing.Token);
            if (result.Code != 0 || !ToolResult.Bool(result.Json, "ok")) { Stop(Failed(result.Error), result.Error); return; }
            Say(ToolResult.Bool(result.Json, "launched") ? T("Pronto! O Stremio está abrindo na TV.", "Done! Stremio is opening on the TV.") : T("Pronto! O Stremio está instalado: abra Apps na TV para encontrá-lo.", "Done! Stremio is installed: open Apps on the TV to find it."), Good);
        }
        catch (OperationCanceledException) { }
        catch (Exception e) { Stop(Failed(e.Message), e.Message); }
        finally { busy = busyInstall = false; bar.IsVisible = false; openPage.IsVisible = false; Refresh(); }
    }

    void Show(string line)
    {
        if (!busyInstall) return;
        if (line.StartsWith("https://")) { signInPage = line; openPage.IsVisible = true; return; }
        if (Step(line) is not { } s) return;
        Say(s.Text, White);
        bar.IsIndeterminate = s.Percent is null; bar.Value = s.Percent ?? 0;
        if (s.Percent is not null) openPage.IsVisible = false;
    }

    void Stop(Trouble t, string? why)
    {
        Say(t.Text, Bad); offered = t.Remedy; details = why;
        remedy.Content = t.Remedy == Remedy.EraseAndInstall ? T("Apagar o antigo e instalar", "Erase the old one and install") : T("Tentar mesmo assim", "Try anyway");
        remedy.IsVisible = t.Remedy != Remedy.None; showDetails.IsVisible = !string.IsNullOrWhiteSpace(why); detailText.Text = why;
    }

    void Say(string text, IBrush color) { message.Text = text; message.Foreground = color; message.IsVisible = true; Dispatcher.UIThread.Post(() => (remedy.IsVisible ? (Control)remedy : message).BringIntoView(), DispatcherPriority.Background); }

    static void Open(string url) { try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { } }

    static TextBlock Text(string text, double size, IBrush color, FontWeight weight = FontWeight.Normal) =>
        new() { Text = text, FontSize = size, Foreground = color, FontWeight = weight, TextWrapping = TextWrapping.Wrap, LineHeight = size * 1.4 };

    // every second piece is bold
    static TextBlock Line(params string[] pieces)
    {
        var t = Text("", 15, White);
        for (int i = 0; i < pieces.Length; i++) t.Inlines!.Add(new Run(pieces[i]) { FontWeight = i % 2 == 1 ? FontWeight.Bold : FontWeight.Normal });
        return t;
    }

    static Button Button(string text, IBrush back, Func<Task> click)
    {
        var b = new Button { Content = text, Background = back, Foreground = White, FontSize = 15, FontWeight = FontWeight.SemiBold, Padding = new Thickness(18, 0), Height = 46, CornerRadius = new CornerRadius(10), VerticalContentAlignment = VerticalAlignment.Center };
        b.Click += async (_, _) => await click();
        return b;
    }

    static Border Section(string number, string title, Control inside)
    {
        var badge = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(13), Background = Purple, Child = new TextBlock { Text = number, Foreground = White, FontWeight = FontWeight.Bold, FontSize = 14, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } };
        var top = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 11, Children = { badge, Text(title, 17, White, FontWeight.Bold) } };
        return new Border { Background = Card, CornerRadius = new CornerRadius(16), Padding = new Thickness(22, 18), Child = new StackPanel { Spacing = 12, Children = { top, inside } } };
    }
}
