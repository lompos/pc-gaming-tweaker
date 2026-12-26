using System.Globalization;
using System.Text.RegularExpressions;

namespace GamingTweaker.Core.Hardware;

public enum GpuVendor { Nvidia, Amd, Intel, Other }

/// <summary>Unknown: Es ließ sich nicht klären, ob es Prozessorgrafik oder eine eigene Karte ist.</summary>
public enum GpuKind { Discrete, Integrated, Unknown }

public enum DriverState { Installed, InterfaceSilent, Missing, Disabled, Error }

/// <summary>Rohdaten eines Grafikgeräts, wie Windows sie meldet.</summary>
public sealed record GpuDevice(string PnpId, string Name, string? Provider, string? Service, int ProblemCode, string? DriverVersion, string? RadeonVersion, string? ClassKey);

public sealed record GpuInfo(string Name, GpuVendor Vendor, GpuKind Kind, DriverState State, string? Version, int ProblemCode, string PnpId, string? ClassKey)
{
    public bool DriverUsable => State == DriverState.Installed;

    public string StateText => State switch
    {
        DriverState.Installed => Tr("Driver installed", "Treiber installiert") + (Version is null ? "" : $" ({Version})"),
        DriverState.InterfaceSilent => Tr("Driver installed, interface not responding", "Treiber installiert, Schnittstelle antwortet nicht"),
        DriverState.Missing => Tr("Graphics driver not installed", "Grafiktreiber nicht installiert"),
        DriverState.Disabled => Tr("Graphics card is disabled in Windows", "Grafikkarte ist in Windows deaktiviert"),
        _ => Tr($"Driver reports an error (code {ProblemCode})", $"Treiber meldet Fehler (Code {ProblemCode})"),
    };

    public static GpuInfo From(GpuDevice d)
    {
        var vendor = Id(d.PnpId, "VEN_") switch { 0x10DE => GpuVendor.Nvidia, 0x1002 => GpuVendor.Amd, 0x8086 => GpuVendor.Intel, _ => GpuVendor.Other };
        var state = Classify(d.Provider, d.Service, d.ProblemCode);
        var deviceId = Id(d.PnpId, "DEV_");
        // Ohne Herstellertreiber meldet Windows nur "Microsoft Basic Display Adapter". Das hilft niemandem weiter.
        var realName = state != DriverState.Missing && !IsMicrosoft(d.Provider);
        var name = realName ? d.Name : vendor switch
        {
            GpuVendor.Nvidia => Tr($"NVIDIA graphics card (ID {deviceId:X4})", $"NVIDIA-Grafikkarte (Kennung {deviceId:X4})"),
            GpuVendor.Amd => Tr($"AMD graphics (ID {deviceId:X4})", $"AMD-Grafik (Kennung {deviceId:X4})"),
            GpuVendor.Intel => Tr($"Intel graphics (ID {deviceId:X4})", $"Intel-Grafik (Kennung {deviceId:X4})"),
            _ => d.Name,
        };
        return new GpuInfo(name, vendor, KindOf(vendor, deviceId, realName ? d.Name : ""), state, realName ? VersionText(vendor, d) : null, d.ProblemCode, d.PnpId, d.ClassKey);
    }

    /// <summary>Entscheidet nur nach dem, was wirklich am Gerät läuft, nicht nach installierten Programmen.</summary>
    internal static DriverState Classify(string? provider, string? service, int problemCode)
    {
        if (problemCode == 22) return DriverState.Disabled;
        if (string.IsNullOrEmpty(service) || service.Equals("BasicDisplay", StringComparison.OrdinalIgnoreCase) || IsMicrosoft(provider)) return DriverState.Missing;
        return problemCode == 0 ? DriverState.Installed : DriverState.Error;
    }

    private static bool IsMicrosoft(string? provider) => string.IsNullOrEmpty(provider) || provider.Contains("Microsoft", StringComparison.OrdinalIgnoreCase);

    private static int Id(string pnpId, string prefix)
    {
        var m = Regex.Match(pnpId, prefix + "([0-9A-F]{4})", RegexOptions.IgnoreCase);
        return m.Success ? int.Parse(m.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture) : 0;
    }

    private static GpuKind KindOf(GpuVendor vendor, int id, string name)
    {
        if (vendor == GpuVendor.Nvidia) return GpuKind.Discrete;
        if (vendor != GpuVendor.Amd) return vendor == GpuVendor.Intel && !name.Contains("Arc", StringComparison.OrdinalIgnoreCase) ? GpuKind.Integrated : GpuKind.Unknown;

        // Kennungsbereiche nach der PCI-ID-Datenbank: Ryzen-Prozessoren mit Grafik gegen Radeon-Karten.
        if (id is 0x1114 or (>= 0x1300 and <= 0x13FF) or (>= 0x1500 and <= 0x16FF) or (>= 0x1900 and <= 0x19FF) or (>= 0x9800 and <= 0x99FF)) return GpuKind.Integrated;
        if (id is >= 0x6600 and <= 0x75FF) return GpuKind.Discrete;
        if (Regex.IsMatch(name, @"\bRX\b|\bPro W|Radeon VII", RegexOptions.IgnoreCase)) return GpuKind.Discrete;
        if (Regex.IsMatch(name, @"Radeon(\(TM\))? Graphics$|\b\d{3}M\b", RegexOptions.IgnoreCase)) return GpuKind.Integrated;
        return GpuKind.Unknown;
    }

    private static string? VersionText(GpuVendor vendor, GpuDevice d)
    {
        if (vendor == GpuVendor.Amd && !string.IsNullOrWhiteSpace(d.RadeonVersion)) return d.RadeonVersion;
        if (vendor != GpuVendor.Nvidia || d.DriverVersion is null) return d.DriverVersion;
        var digits = string.Concat(d.DriverVersion.Split('.').TakeLast(2).Select((p, i) => i == 1 ? p.PadLeft(4, '0') : p));
        return digits.Length < 5 ? d.DriverVersion : $"{digits[^5..^2]}.{digits[^2..]}";
    }
}
