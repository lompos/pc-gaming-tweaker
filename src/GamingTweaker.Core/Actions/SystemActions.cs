using System.Globalization;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Actions;

/// <summary>Ein optischer Effekt von Windows.</summary>
public sealed class UiEffectAction(UiEffect effect, bool on) : ITweakAction
{
    public string Key => $"ui:{effect}";
    public Snapshot Read(ISystem s) => Snapshot.Of(s.Ui.Get(effect) ? "1" : "0");
    public ActionState State(ISystem s) => (s.Ui.Get(effect) == on).AsState();
    public void Apply(ISystem s) => s.Ui.Set(effect, on);
    public void Restore(ISystem s, Snapshot original) => s.Ui.Set(effect, original.Data == "1");
}

public sealed class MouseAccelerationOffAction : ITweakAction
{
    public string Key => "ui:mouse";

    public Snapshot Read(ISystem s) => s.Ui.Mouse is var m ? Snapshot.Of($"{m.Threshold1},{m.Threshold2},{m.Speed}") : Snapshot.Missing;
    public ActionState State(ISystem s) => (s.Ui.Mouse.Speed == 0).AsState();
    public void Apply(ISystem s) => s.Ui.Mouse = default;

    public void Restore(ISystem s, Snapshot original)
    {
        var p = original.Data!.Split(',').Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        s.Ui.Mouse = new MouseAcceleration(p[0], p[1], p[2]);
    }
}

/// <summary>Aktiviert den versteckten Windows-Plan "Ultimative Leistung" über eine eigene Kopie mit fester Kennung.</summary>
public sealed class UltimatePowerPlanAction : ITweakAction
{
    public static readonly Guid Template = new("e9a42b02-d5df-448d-aa00-03f14749eb61");
    public static readonly Guid OwnCopy = new("6f1c2a54-3b1e-4c58-9b0a-5d7e2f9a1c11");
    private static readonly string[] KnownNames = ["Ultimate Performance", "Ultimative Leistung"];

    public string Key => "power:scheme";
    public Snapshot Read(ISystem s) => Snapshot.Of(s.Power.ActiveScheme.ToString());

    public ActionState State(ISystem s)
    {
        var active = s.Power.ActiveScheme;
        // Andere Tools legen eigene Kopien an. Auch die zählen als "bereits gesetzt". Die Vorlage nennt den Namen in der Sprache dieses Windows.
        var name = s.Power.SchemeName(active);
        return (active == OwnCopy || active == Template || (name is not null && KnownNames.Append(s.Power.SchemeName(Template)).Contains(name, StringComparer.OrdinalIgnoreCase))).AsState();
    }

    public void Apply(ISystem s)
    {
        if (!s.Power.SchemeExists(OwnCopy)) s.Power.Duplicate(Template, OwnCopy);
        if (!s.Power.SchemeExists(OwnCopy)) throw new InvalidOperationException(Tr("This PC does not support this power plan.", "Dieser PC bietet den Energieplan nicht an."));
        s.Power.Activate(OwnCopy);
    }

    public void Restore(ISystem s, Snapshot original)
    {
        var old = Guid.Parse(original.Data!);
        if (!s.Power.SchemeExists(old)) throw new InvalidOperationException(Tr("The previous power plan no longer exists. Please choose a plan in Windows yourself.", "Der frühere Energieplan existiert nicht mehr. Bitte wähle in Windows selbst einen Plan."));
        s.Power.Activate(old);
        if (old != OwnCopy && s.Power.SchemeExists(OwnCopy)) s.Power.Delete(OwnCopy);
    }
}

/// <summary>Zeit bis Bildschirm-aus oder Standby im gerade aktiven Energieplan. Gesichert werden die Werte aller Pläne.</summary>
public sealed class PowerTimeoutAction(string name, bool onBattery, Guid subGroup, Guid setting, uint seconds) : ITweakAction
{
    public string Key => $"power:timeout:{name}:{(onBattery ? "dc" : "ac")}";

    private uint? Value(ISystem s, Guid scheme) => s.Power.ReadIndex(scheme, onBattery, subGroup, setting);

    /// <summary>Der aktive Plan steht vorn.</summary>
    public Snapshot Read(ISystem s)
    {
        var active = s.Power.ActiveScheme;
        if (Value(s, active) is null) throw new InvalidOperationException(Tr("This power option is not available here.", "Diese Energieoption gibt es hier nicht."));
        return Snapshot.Of(string.Join(';', s.Power.Schemes.OrderByDescending(p => p == active).Where(p => Value(s, p) is not null).Select(p => $"{p}|{Value(s, p)}")));
    }

    public ActionState State(ISystem s) => (Value(s, s.Power.ActiveScheme) == seconds).AsState();
    public void Apply(ISystem s) => s.Power.WriteIndex(s.Power.ActiveScheme, onBattery, subGroup, setting, seconds);

    public void Restore(ISystem s, Snapshot original)
    {
        foreach (var (scheme, value) in Targets(s, original)) s.Power.WriteIndex(scheme, onBattery, subGroup, setting, value);
    }

    public bool Matches(ISystem s, Snapshot expected) => Targets(s, expected).All(t => Value(s, t.Scheme) == t.Value);

    /// <summary>
    /// Pläne, die es nicht mehr gibt, fallen weg. Ein später dazugekommener Plan, der noch unseren Wert trägt,
    /// bekommt den früheren Wert des damals aktiven Plans.
    /// </summary>
    private List<(Guid Scheme, uint Value)> Targets(ISystem s, Snapshot saved)
    {
        var old = saved.Data!.Split(';').Select(x => x.Split('|')).Select(p => (Scheme: Guid.Parse(p[0]), Value: uint.Parse(p[1], CultureInfo.InvariantCulture))).ToList();
        var active = s.Power.ActiveScheme;
        var result = old.Where(o => s.Power.SchemeExists(o.Scheme)).ToList();
        if (old.All(o => o.Scheme != active) && this.IsApplied(s)) result.Add((active, old[0].Value));
        return result;
    }
}

public sealed class HibernateOnAction : ITweakAction
{
    public string Key => "power:hibernate";
    public Snapshot Read(ISystem s) => Snapshot.Of(s.Power.HibernateEnabled ? "1" : "0");
    public ActionState State(ISystem s) => s.Power.HibernateEnabled.AsState();
    public void Apply(ISystem s) => s.Power.SetHibernate(true);
    public void Restore(ISystem s, Snapshot original) => s.Power.SetHibernate(original.Data == "1");
}

public sealed class DisplayHertzAction(string device, int hertz) : ITweakAction
{
    public string Key => $"display:{device}:hertz";

    private DisplayMode Mode(ISystem s) => s.Displays.Current().FirstOrDefault(d => d.Device == device)
                                           ?? throw new InvalidOperationException(Tr("The monitor is no longer connected.", "Der Monitor ist nicht mehr angeschlossen."));

    public Snapshot Read(ISystem s) => Snapshot.Of(Mode(s).Hertz.ToString(CultureInfo.InvariantCulture));

    // Windows meldet 59,94 Hz mal als 59 und mal als 60.
    public ActionState State(ISystem s) => (Mode(s).Hertz >= hertz - 1).AsState();
    public bool Matches(ISystem s, Snapshot expected) => Math.Abs(Mode(s).Hertz - int.Parse(expected.Data!, CultureInfo.InvariantCulture)) <= 1;
    public void Apply(ISystem s) => s.Displays.SetHertz(device, hertz);
    public void Restore(ISystem s, Snapshot original) => s.Displays.SetHertz(device, int.Parse(original.Data!, CultureInfo.InvariantCulture));
}

public sealed class BluetoothOffAction : ITweakAction
{
    public string Key => "radio:bluetooth";
    public Snapshot Read(ISystem s) => s.Bluetooth.IsOn is { } on ? Snapshot.Of(on ? "1" : "0") : Snapshot.Missing;
    public ActionState State(ISystem s) => (s.Bluetooth.IsOn == false).AsState();
    public void Apply(ISystem s) => s.Bluetooth.Set(false);
    public void Restore(ISystem s, Snapshot original) => s.Bluetooth.Set(original.Data == "1");
}

/// <summary>
/// Energiesparendes Ethernet einer Netzwerkkarte abschalten. Ob es das gibt, sagt der installierte Treiber selbst,
/// deshalb spielt der Hersteller keine Rolle. Die Karte startet beim Ändern kurz neu.
/// </summary>
public sealed class NetworkPowerSavingOffAction(NetworkAdapter adapter, string keyword) : ITweakAction
{
    /// <summary>
    /// „*EEE“ ist der von Microsoft genormte Name, den unter anderem Realtek, Killer, Broadcom und ASIX nutzen. Intel hat einen eigenen.
    /// Bei beiden heißt 0 aus. Weitere Sparschalter der Hersteller sind nicht dokumentiert und bleiben unberührt.
    /// </summary>
    private static readonly string[] Keywords = ["*EEE", "EEELinkAdvertisement"];

    private readonly RegistryAction _value = RegistryAction.Text(RegistryRoot.Machine, adapter.ClassKey, keyword, "0");

    private static string Offer(NetworkAdapter adapter, string keyword) => $@"{adapter.ClassKey}\Ndi\Params\{keyword}";

    /// <summary>null, wenn der Treiber die Funktion nicht anbietet.</summary>
    public static NetworkPowerSavingOffAction? For(ISystem s, NetworkAdapter adapter) =>
        Keywords.FirstOrDefault(k => IsOffered(s, adapter, k)) is { } keyword ? new(adapter, keyword) : null;

    /// <summary>Der Intel-Treiber von Windows nennt nur den Standard und keine Auswahl.</summary>
    private static bool IsOffered(ISystem s, NetworkAdapter adapter, string keyword)
    {
        var offer = Offer(adapter, keyword);
        return s.Registry.KeyExists(RegistryRoot.Machine, offer + @"\enum")
            ? s.Registry.Get(RegistryRoot.Machine, offer + @"\enum", "0") is not null
            : s.Registry.Get(RegistryRoot.Machine, offer, "default") is not null || s.Registry.Get(RegistryRoot.Machine, adapter.ClassKey, keyword) is not null;
    }

    public string Key => $"net:eee:{adapter.Id}";
    public Snapshot Read(ISystem s) => _value.Read(s);
    public bool Matches(ISystem s, Snapshot expected) => _value.Matches(s, expected);

    /// <summary>Fehlt der Wert, gilt der Standard, den der Treiber mitbringt.</summary>
    public ActionState State(ISystem s)
    {
        if (s.Registry.Get(RegistryRoot.Machine, adapter.ClassKey, keyword) is { } own) return IsZero(own).AsState();
        if (s.Registry.Get(RegistryRoot.Machine, Offer(adapter, keyword), "default") is not { } standard) return ActionState.Unknown;
        return IsZero(standard) ? ActionState.SetByDefault : ActionState.NotSet;
    }

    private static bool IsZero(RegistryData data) => Convert.ToString(data.Value, CultureInfo.InvariantCulture)?.Trim() == "0";

    public void Apply(ISystem s)
    {
        _value.Apply(s);
        s.Network.Restart(adapter.Id);
    }

    public void Restore(ISystem s, Snapshot original)
    {
        _value.Restore(s, original);
        s.Network.Restart(adapter.Id);
    }
}

/// <summary>Entfernt einen Eintrag aus der Startkonfiguration.</summary>
public sealed class BootElementRemovedAction(string element) : ITweakAction
{
    public string Element => element;
    public string Key => $"boot:{element}";
    public Snapshot Read(ISystem s) => s.Boot.Get(element) is { } value ? Snapshot.Of(value) : Snapshot.Missing;
    public ActionState State(ISystem s) => (s.Boot.Get(element) is null).AsState();
    public void Apply(ISystem s) => s.Boot.Delete(element);

    public void Restore(ISystem s, Snapshot original)
    {
        if (original.Exists) s.Boot.Set(element, original.Data!);
        else s.Boot.Delete(element);
    }
}

/// <summary>Stellt einen Dienst auf Manuell oder Deaktiviert. Fehlt er, gibt es nichts zu tun.</summary>
public sealed class ServiceStartAction(string service, ServiceStart target) : ITweakAction
{
    public string Service => service;
    public string Key => $"service:{service}";

    private bool Stops => target == ServiceStart.Disabled;

    public Snapshot Read(ISystem s) => s.Services.Get(service) is { } i ? Snapshot.Of($"{i.Start}|{(i.Running ? 1 : 0)}") : Snapshot.Missing;

    public ActionState State(ISystem s) => (s.Services.Get(service) is not { } i || (i.Start >= target && !(Stops && i.Running))).AsState();

    public void Apply(ISystem s)
    {
        s.Services.SetStart(service, target);
        if (Stops) s.Services.Stop(service);
    }

    public void Restore(ISystem s, Snapshot original)
    {
        if (!original.Exists) return;
        var (start, running) = Split(original);
        s.Services.SetStart(service, start);
        if (Stops && running) s.Services.Start(service);
    }

    // Dienste starten und stoppen auch von selbst. Nur ein vorher laufender Dienst muss danach wieder laufen.
    public bool Matches(ISystem s, Snapshot expected)
    {
        if (s.Services.Get(service) is not { } now) return !expected.Exists;
        if (!expected.Exists) return false;
        var (start, running) = Split(expected);
        return now.Start == start && (!Stops || !running || now.Running);
    }

    private static (ServiceStart, bool) Split(Snapshot s) => s.Data!.Split('|') is var p ? (Enum.Parse<ServiceStart>(p[0]), p[1] == "1") : default;
}

/// <summary>Meldet die Update-Quelle für andere Microsoft-Produkte ab.</summary>
public sealed class MicrosoftUpdateOffAction : ITweakAction
{
    public string Key => "wu:microsoft-update";
    public Snapshot Read(ISystem s) => Snapshot.Of(s.WindowsUpdate.MicrosoftUpdateRegistered ? "1" : "0");
    public ActionState State(ISystem s) => (!s.WindowsUpdate.MicrosoftUpdateRegistered).AsState();
    public void Apply(ISystem s) => s.WindowsUpdate.SetMicrosoftUpdate(false);
    public void Restore(ISystem s, Snapshot original) => s.WindowsUpdate.SetMicrosoftUpdate(original.Data == "1");
}
