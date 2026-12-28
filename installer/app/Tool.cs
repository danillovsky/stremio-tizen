// Runs the bundled apps2samsung-cli (GPL-3.0), which finds the TV, signs the package for it and installs it. Its answer
// is one JSON object on stdout; the steps come on stderr, a line each.
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace StremioInstaller;

public sealed record ToolResult(int Code, JsonElement? Json, string LastLine)
{
    public string Error => Str(Json, "error") ?? LastLine;
    public static string? Str(JsonElement? e, string name) =>
        e is { ValueKind: JsonValueKind.Object } o && o.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    public static bool Bool(JsonElement? e, string name) =>
        e is { ValueKind: JsonValueKind.Object } o && o.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;
    public static JsonElement? Get(JsonElement? e, string name) =>
        e is { ValueKind: JsonValueKind.Object } o && o.TryGetProperty(name, out var v) ? v : null;
}

public interface ITool
{
    Task<ToolResult> Run(IReadOnlyList<string> args, Action<string>? step, CancellationToken ct);
}

public sealed class Tool : ITool
{
    readonly string exe;
    public Tool(string exe) { this.exe = exe; }

    public async Task<ToolResult> Run(IReadOnlyList<string> args, Action<string>? step, CancellationToken ct)
    {
        var info = new ProcessStartInfo(exe)
        {
            RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
            UseShellExecute = false, CreateNoWindow = true,
        };
        foreach (var a in args) info.ArgumentList.Add(a);
        using var p = Process.Start(info) ?? throw new InvalidOperationException("the installer's tool did not start");
        p.StandardInput.Close();
        using var kill = ct.Register(() => { try { p.Kill(entireProcessTree: true); } catch { } });
        string last = "";
        var errors = Task.Run(async () =>
        {
            while (await p.StandardError.ReadLineAsync() is { } line)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (!line.StartsWith("http")) last = line.Trim();
                step?.Invoke(line.Trim());
            }
        });
        string output = await p.StandardOutput.ReadToEndAsync();
        await errors;
        await p.WaitForExitAsync();
        ct.ThrowIfCancellationRequested();
        return new ToolResult(p.ExitCode, Parse(output), last);
    }

    public static JsonElement? Parse(string output)
    {
        int from = output.IndexOf('{');
        if (from < 0) return null;
        try { using var d = JsonDocument.Parse(output[from..]); return d.RootElement.Clone(); }
        catch (JsonException) { return null; }
    }
}
