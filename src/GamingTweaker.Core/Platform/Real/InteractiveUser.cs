using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32;

namespace GamingTweaker.Core.Platform.Real;

/// <summary>
/// Der Mensch am PC. Bestätigt jemand die Adminabfrage mit einem anderen Konto, läuft das Programm unter diesem Konto,
/// die Einstellungen sollen aber beim angemeldeten Benutzer landen. Ihm gehört der Desktop dieser Sitzung.
/// </summary>
public sealed class InteractiveUser : IUserContext
{
    public string Sid { get; }
    public bool IsProcessUser { get; }
    public string LocalAppData { get; }
    public string RoamingAppData { get; }

    private InteractiveUser(string sid, string processSid)
    {
        Sid = sid;
        IsProcessUser = sid == processSid;
        if (IsProcessUser)
        {
            LocalAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            RoamingAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return;
        }
        using var profile = Registry.LocalMachine.OpenSubKey($@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList\{sid}");
        var home = profile?.GetValue("ProfileImagePath") as string ?? throw new InvalidOperationException(Tr("The profile folder of the signed-in user was not found.", "Profilordner des angemeldeten Benutzers nicht gefunden."));
        LocalAppData = Path.Combine(home, "AppData", "Local");
        RoamingAppData = Path.Combine(home, "AppData", "Roaming");
    }

    public static InteractiveUser Detect()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var own = identity.User!.Value;
        var sid = ShellOwner() ?? SessionOwner();
        if (sid is null)
        {
            using var self = Process.GetCurrentProcess();
            // In Sitzung 0 laufen nur Dienste und automatische Tests, dort ist niemand angemeldet.
            sid = self.SessionId == 0 ? own : throw new InvalidOperationException(Tr("The signed-in user could not be identified. You need to sign out and sign back in, then try again.", "Der angemeldete Benutzer ließ sich nicht erkennen. Melde dich ab und wieder an, dann versuch es noch einmal."));
        }
        return new InteractiveUser(sid, own);
    }

    /// <summary>Besitzer von Desktop und Taskleiste. Andere Explorer-Fenster können einem Administrator gehören.</summary>
    private static string? ShellOwner()
    {
        var window = GetShellWindow();
        if (window == 0 || GetWindowThreadProcessId(window, out var id) == 0) return null;
        var process = OpenProcess(0x1000 /* QUERY_LIMITED_INFORMATION */, false, id);
        if (process == 0) return null;
        try
        {
            if (!OpenProcessToken(process, 0x0008 /* QUERY */, out var token)) return null;
            try
            {
                using var owner = new WindowsIdentity(token);
                return owner.User?.Value;
            }
            finally { CloseHandle(token); }
        }
        finally { CloseHandle(process); }
    }

    /// <summary>Wer an dieser Sitzung angemeldet ist, falls gerade kein Desktop läuft.</summary>
    private static string? SessionOwner()
    {
        var (user, domain) = (Info(5), Info(7));
        if (string.IsNullOrEmpty(user)) return null;
        try { return new NTAccount(domain ?? "", user).Translate(typeof(SecurityIdentifier)).Value; }
        catch (IdentityNotMappedException) { return null; }

        static string? Info(int what)
        {
            if (!WTSQuerySessionInformation(0, -1, what, out var text, out _)) return null;
            try { return Marshal.PtrToStringUni(text); }
            finally { WTSFreeMemory(text); }
        }
    }

    [DllImport("user32.dll")] private static extern nint GetShellWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(nint window, out int process);
    [DllImport("wtsapi32.dll", EntryPoint = "WTSQuerySessionInformationW")] private static extern bool WTSQuerySessionInformation(nint server, int session, int what, out nint text, out int size);
    [DllImport("wtsapi32.dll")] private static extern void WTSFreeMemory(nint memory);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern nint OpenProcess(uint access, bool inherit, int id);
    [DllImport("kernel32.dll")] private static extern bool CloseHandle(nint handle);
    [DllImport("advapi32.dll", SetLastError = true)] private static extern bool OpenProcessToken(nint process, uint access, out nint token);
}
