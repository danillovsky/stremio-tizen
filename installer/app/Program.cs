using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace StremioInstaller;

public sealed class App : Application
{
    public override void Initialize()
    {
        Name = "Instalador Stremio TV";
        RequestedThemeVariant = ThemeVariant.Dark;
        Styles.Add(new FluentTheme());
    }
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var exe = Package.Find("tool", OperatingSystem.IsWindows() ? "apps2samsung-cli.exe" : "apps2samsung-cli");
            var window = new MainWindow(exe is null ? null : new Tool(exe), Package.Bundled(), Words.ThisComputer());
            desktop.MainWindow = window;
            window.Opened += async (_, _) => await window.Begin(lookOnline: true);
        }
        base.OnFrameworkInitializationCompleted();
    }
}

public static class Program
{
    [STAThread]
    public static void Main(string[] args) => AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().StartWithClassicDesktopLifetime(args);
}
