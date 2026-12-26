using System.Diagnostics;
using System.Text;

namespace GamingTweaker.Core.Platform.Real;

/// <summary>Startet Bordmittel aus System32, nie etwas aus dem Suchpfad.</summary>
internal static class Tool
{
    public static (int ExitCode, string Output) Run(string exe, params string[] args)
    {
        var info = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, exe))
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = Encoding.Latin1, StandardErrorEncoding = Encoding.Latin1,
        };
        foreach (var arg in args) info.ArgumentList.Add(arg);
        using var process = Process.Start(info) ?? throw new InvalidOperationException(Tr($"{exe} could not be started.", $"{exe} ließ sich nicht starten."));
        var error = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEndAsync();
        if (!process.WaitForExit(60_000))
        {
            process.Kill(true);
            throw new TimeoutException(Tr($"{exe} is not responding.", $"{exe} antwortet nicht."));
        }
        return (process.ExitCode, output.GetAwaiter().GetResult() + error.GetAwaiter().GetResult());
    }

    public static void Require(string exe, params string[] args)
    {
        var (code, _) = Run(exe, args);
        if (code != 0) throw new InvalidOperationException(Tr($"{exe} {string.Join(' ', args)} reports error {code}.", $"{exe} {string.Join(' ', args)} meldet Fehler {code}."));
    }
}
