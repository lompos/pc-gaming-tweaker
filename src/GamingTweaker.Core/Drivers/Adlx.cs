using System.Runtime.InteropServices;
using GamingTweaker.Core.Platform;
using GamingTweaker.Core.Platform.Real;

namespace GamingTweaker.Core.Drivers;

/// <summary>
/// Tessellation und Anti-Lag über AMDs offizielle ADLX-Bibliothek. Die Nummern sind Plätze in den Funktionstabellen
/// aus ISystem.h und I3DSettings.h. Nicht auf echter AMD-Hardware getestet.
/// </summary>
public sealed class Adlx : IAmdSettings, IDisposable
{
    private const int SystemGetGpus = 1, SystemGet3DSettings = 7;
    private const int Release = 1, QueryInterfaceSlot = 2, IsSupported = 3;
    private const int GpuType = 5, ListSize = 3, ListAtGpu = 11, Discrete = 2;
    private const int GetAntiLag = 3, GetTessellation = 13;

    private readonly WriteGuard _guard;
    private readonly nint _library, _system, _settings, _gpu;

    public string? Unavailable { get; }

    public Adlx(bool readOnly)
    {
        _guard = new WriteGuard(readOnly);
        if (!NativeLibrary.TryLoad(Path.Combine(Environment.SystemDirectory, "amdadlx64.dll"), out _library))
        {
            Unavailable = Tr("The AMD driver interface is missing.", "Die AMD-Treiberschnittstelle fehlt.");
            return;
        }
        // Mit der Version des installierten Treibers starten, dann passt sie immer zueinander.
        if (!NativeLibrary.TryGetExport(_library, "ADLXQueryFullVersion", out var ask) ||
            !NativeLibrary.TryGetExport(_library, "ADLXInitialize", out var start) ||
            Marshal.GetDelegateForFunctionPointer<QueryVersion>(ask)(out var version) != 0 ||
            Marshal.GetDelegateForFunctionPointer<Initialize>(start)(version, out _system) is not (0 or 2) || _system == 0)
        {
            Unavailable = Tr("The AMD driver interface is not responding.", "Die AMD-Treiberschnittstelle antwortet nicht.");
            return;
        }
        if (Slot<GetObject>(_system, SystemGet3DSettings)(_system, out _settings) != 0 || (_gpu = FindCard()) == 0)
            Unavailable = Tr("The AMD driver reports no graphics card.", "Der AMD-Treiber meldet keine Grafikkarte.");
    }

    /// <summary>Nimmt die eigene Karte, nicht die Grafik im Ryzen-Prozessor.</summary>
    private nint FindCard()
    {
        if (Slot<GetObject>(_system, SystemGetGpus)(_system, out var list) != 0) return 0;
        try
        {
            nint fallback = 0;
            var count = Slot<GetCount>(list, ListSize)(list);
            for (var i = 0u; i < count; i++)
            {
                if (Slot<GetAt>(list, ListAtGpu)(list, i, out var gpu) != 0) continue;
                if (Slot<GetInt>(gpu, GpuType)(gpu, out var type) == 0 && type == Discrete)
                {
                    Free(fallback);
                    return gpu;
                }
                if (fallback == 0) fallback = gpu;
                else Free(gpu);
            }
            return fallback;
        }
        finally { Free(list); }
    }

    public (int Mode, int Level)? Tessellation => With<(int, int)?>(GetTessellation, t =>
    {
        if (!Supported(t)) return null;
        Check(Slot<GetInt>(t, 4)(t, out var mode));
        Check(Slot<GetInt>(t, 5)(t, out var level));
        return (mode, level);
    });

    public void SetTessellation(int mode, int level)
    {
        _guard.Demand();
        With<object?>(GetTessellation, t =>
        {
            Check(Slot<SetInt>(t, 6)(t, mode));
            // Eine Stufe gibt es nur im Modus "Anwendungseinstellungen überschreiben".
            if (mode == 2) Check(Slot<SetInt>(t, 7)(t, level));
            return null;
        });
    }

    public (bool Enabled, int Level)? AntiLag => With<(bool, int)?>(GetAntiLag, a =>
    {
        if (!Supported(a)) return null;
        Check(Slot<GetFlag>(a, 4)(a, out var on));
        return (on != 0, WithLevel(a, l =>
        {
            var code = Slot<GetInt>(l, AntiLagGetLevel)(l, out var level);
            if (code == NotSupported) return 0;
            Check(code);
            return level;
        }) ?? 0);
    });

    public void SetAntiLag(bool enabled, int level)
    {
        _guard.Demand();
        With<object?>(GetAntiLag, a =>
        {
            // Zuerst die Stufe: Anti-Lag 2/+ soll auch nicht für einen Moment laufen.
            WithLevel(a, l =>
            {
                var code = Slot<SetInt>(l, AntiLagSetLevel)(l, level);
                if (code != NotSupported || level != 0) Check(code);
                return 0;
            });
            Check(Slot<SetFlag>(a, 5)(a, enabled ? (byte)1 : (byte)0));
            return null;
        });
    }

    private const int AntiLagGetLevel = 6, AntiLagSetLevel = 7, NotSupported = 12;

    /// <summary>Neuere Treiber kennen zusätzlich eine Stufe. Ältere haben nur das normale Anti-Lag.</summary>
    private static int? WithLevel(nint antiLag, Func<nint, int> use)
    {
        if (Slot<QueryObject>(antiLag, QueryInterfaceSlot)(antiLag, "IADLX3DAntiLag1", out var newer) != 0 || newer == 0) return null;
        try { return use(newer); }
        finally { Free(newer); }
    }

    private T With<T>(int slot, Func<nint, T> use)
    {
        if (Unavailable is not null) throw new InvalidOperationException(Unavailable);
        Check(Slot<GetForGpu>(_settings, slot)(_settings, _gpu, out var feature));
        try { return use(feature); }
        finally { Free(feature); }
    }

    private static bool Supported(nint feature)
    {
        Check(Slot<GetFlag>(feature, IsSupported)(feature, out var yes));
        return yes != 0;
    }

    /// <summary>0 bis 2 heißen: geklappt, war schon an, war schon gestartet.</summary>
    private static void Check(int code)
    {
        if (code is < 0 or > 2) throw new InvalidOperationException(Tr($"The AMD driver reports error {code}.", $"Der AMD-Treiber meldet Fehler {code}."));
    }

    private static T Slot<T>(nint obj, int index) where T : Delegate =>
        Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj), index * nint.Size));

    private static void Free(nint obj)
    {
        if (obj != 0) Slot<GetCount>(obj, Release)(obj);
    }

    public void Dispose()
    {
        Free(_gpu);
        Free(_settings);
        if (_system != 0 && NativeLibrary.TryGetExport(_library, "ADLXTerminate", out var stop)) Marshal.GetDelegateForFunctionPointer<Terminate>(stop)();
    }

    private delegate int Initialize(ulong version, out nint system);
    private delegate int QueryVersion(out ulong version);
    private delegate int Terminate();
    private delegate int GetObject(nint self, out nint value);
    private delegate int GetForGpu(nint self, nint gpu, out nint value);
    private delegate int GetAt(nint self, uint index, out nint value);
    private delegate uint GetCount(nint self);
    private delegate int GetInt(nint self, out int value);
    private delegate int SetInt(nint self, int value);
    private delegate int GetFlag(nint self, out byte value);
    private delegate int SetFlag(nint self, byte value);
    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)] private delegate int QueryObject(nint self, string id, out nint value);
}
