// What the viewer reads, and how the tool's answers turn into it. No window here: tests/ checks it.
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace StremioInstaller;

public enum Remedy { None, Anyway, EraseAndInstall }
public sealed record Trouble(string Text, Remedy Remedy = Remedy.None);

public static class Words
{
    public static bool Portuguese = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pt";
    public static string T(string pt, string en) => Portuguese ? pt : en;

    public static bool IsTvAddress(string? text)
    {
        var parts = (text ?? "").Trim().Split('.');
        return parts.Length == 4 && parts.All(p => p.Length is > 0 and <= 3 && p.All(char.IsAsciiDigit) && int.Parse(p) <= 255)
            && int.Parse(parts[0]) is > 0 and < 224 and not 127;
    }

    // the address this computer has on its network (nothing is sent: a UDP "connection" only picks the route)
    public static string? ThisComputer()
    {
        try
        {
            using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
            s.Connect("8.8.8.8", 53);
            return (s.LocalEndPoint as IPEndPoint)?.Address.ToString();
        }
        catch { return null; }
    }

    static readonly Regex Percent = new(@"(\d{1,3})\s*%", RegexOptions.Compiled);

    // a line of the tool as a step to show; null for a line that changes nothing
    public static (string Text, int? Percent)? Step(string line)
    {
        bool Has(string part) => line.Contains(part, StringComparison.OrdinalIgnoreCase);
        if (Has("http") || line.StartsWith("warning", StringComparison.OrdinalIgnoreCase)) return null;
        if (Percent.Match(line) is { Success: true } m && Has("install")) return (T("Enviando o app para a TV…", "Sending the app to the TV…"), Math.Min(100, int.Parse(m.Groups[1].Value)));
        if (Has("sign-in") || Has("sign in") || Has("signing in") || Has("browser"))
            return (T("Entre na sua conta Samsung na página que abriu no navegador e volte aqui.", "Sign in to your Samsung account on the page that opened in the browser, then come back here."), null);
        if (Has("launch")) return (T("Abrindo o Stremio na TV…", "Opening Stremio on the TV…"), null);
        if (Has("certificate") || Has("CSR") || Has("key pair") || Has("password")) return (T("Preparando a assinatura para a sua TV…", "Preparing the signature for your TV…"), null);
        if (Has("signing") || Has("packag")) return (T("Assinando o app para a sua TV…", "Signing the app for your TV…"), null);
        if (Has("removing")) return (T("Removendo a versão antiga…", "Removing the old version…"), null);
        if (Has("install")) return (T("Enviando o app para a TV…", "Sending the app to the TV…"), null);
        if (Has("checking") || Has("reading") || Has("connect")) return (T("Conversando com a TV…", "Talking to the TV…"), null);
        return null;
    }

    // why the TV is not ready (the tool's "problem"); null when it is
    public static Trouble? NotReady(string? problem, string? thisComputer)
    {
        string ip = thisComputer ?? T("o IP deste computador", "this computer's IP");
        return problem switch
        {
            null or "" or "None" => null,
            "DeveloperModeOff" => new(T($"O Modo de desenvolvedor está desligado na TV. Siga o passo 1: abra Apps, digite 12345, ligue o Developer mode e coloque {ip}. Depois reinicie a TV.",
                                        $"Developer mode is off on the TV. Follow step 1: open Apps, type 12345, turn Developer mode on and enter {ip}. Then restart the TV."), Remedy.Anyway),
            "IpMismatch" or "IpReversed" => new(T($"A TV está liberada para outro computador. Abra Apps, digite 12345 de novo e troque o IP por {ip}. Depois reinicie a TV.",
                                        $"The TV is set up for another computer. Open Apps, type 12345 again and change the IP to {ip}. Then restart the TV."), Remedy.Anyway),
            "RelayDown" => new(T($"O IP colocado no Modo de desenvolvedor é o da própria TV. Troque por {ip} e reinicie a TV.",
                                 $"The IP entered in Developer mode is the TV's own. Change it to {ip} and restart the TV."), Remedy.Anyway),
            _ => new(T("Falta reiniciar a TV. Segure o botão de ligar do controle até ela apagar e acender de novo, ou tire da tomada por 1 minuto.",
                       "The TV still needs a restart. Hold the remote's power button until it turns off and on again, or unplug it for a minute."), Remedy.Anyway),
        };
    }

    // why an install stopped; the tool's own words stay available under "details"
    public static Trouble Failed(string error)
    {
        bool Has(string part) => error.Contains(part, StringComparison.OrdinalIgnoreCase);
        if (Has("--allow-remove") || Has("different certificate") || Has("different signing certificate"))
            return new(T("A TV já tem um Stremio assinado por outro computador. Para instalar este, é preciso remover o antigo, o que apaga o login e os ajustes dele na TV.",
                         "The TV already has a Stremio signed by another computer. To install this one the old one must be removed, which erases its sign-in and settings on the TV."), Remedy.EraseAndInstall);
        if (Has("free space")) return new(T("A TV está sem espaço. Apague alguns apps nela e tente de novo.", "The TV is out of space. Delete some apps on it and try again."));
        if (Has("No sign-in arrived") || Has("authenticate")) return new(T("O login na conta Samsung não foi concluído. Clique em Instalar e entre na página que abrir no navegador.", "The Samsung sign-in was not finished. Click Install and sign in on the page that opens in the browser."));
        if (Has("Port ") && Has("in use")) return new(T("Outro programa está usando a porta do login Samsung. Feche o Apps2Samsung, se estiver aberto, e tente de novo.", "Another program is using the Samsung sign-in's port. Close Apps2Samsung if it is open, then try again."));
        if (Has("only becomes valid") || Has("isn't valid yet")) return new(T("A assinatura ainda não está valendo por diferença de horário. Confira o relógio da TV e do computador e tente de novo em alguns minutos.", "The signature is not valid yet because of a clock difference. Check the clock on the TV and the computer, then try again in a few minutes."));
        if (Has("[118, -12]")) return new(T("A TV recusou a assinatura. Confira se ela está com internet e com a data e a hora certas, e tente de novo.", "The TV refused the signature. Check that it has internet access and the right date and time, then try again."));
        if (Has("newer Tizen") || Has("[118, -4]") || Has("[118, -19]")) return new(T("Esta TV recusou o app: ele precisa de Tizen 4 ou mais novo (TVs de 2018 em diante).", "This TV refused the app: it needs Tizen 4 or newer (TVs from 2018 on)."));
        if (Has("No Samsung TV answers")) return new(T("Nenhuma TV Samsung respondeu nesse IP. Confira se ela está ligada, na mesma rede deste computador, e se o IP está certo.", "No Samsung TV answered at that IP. Check that it is on, on the same network as this computer, and that the IP is right."));
        if (Has("over SDB") || Has("interrupted") || Has("dropped")) return new(T("A TV parou de responder. Tire da tomada por 30 segundos, ligue de novo e tente outra vez.", "The TV stopped answering. Unplug it for 30 seconds, turn it on and try again."));
        if (Has("Stopped before installing")) return new(T("A TV ainda não está pronta. Confira o passo 1 e reinicie a TV.", "The TV is not ready yet. Check step 1 and restart the TV."), Remedy.Anyway);
        return new(T("Não deu para instalar. Os detalhes abaixo mostram o motivo que a TV informou.", "The install did not work. The details below show the reason the TV gave."));
    }

    public static bool Newer(string candidate, string than) =>
        Version.TryParse(candidate.TrimStart('v'), out var a) && Version.TryParse(than.TrimStart('v'), out var b) && a > b;
}
