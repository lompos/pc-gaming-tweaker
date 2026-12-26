using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using GamingTweaker.Core.Platform;
using GamingTweaker.Core.Platform.Real;

namespace GamingTweaker.Core.Drivers;

/// <summary>
/// Globale 3D-Einstellungen über NVIDIAs offizielle NVAPI. Kennungen und Aufbau nach nvapi.h und nvapi_interface.h.
/// Jede Änderung wird gespeichert und danach mit einer neuen Sitzung gelesen, also so, wie Spiele sie sehen.
/// </summary>
public sealed class NvApi : INvidiaSettings
{
    private const int Ok = 0, SettingNotFound = -160;
    private const int TextChars = 2048, BinaryUnion = 4100;

    // Aufbau von NVDRS_SETTING_V1 (pack 4)
    internal const int SettingSize = 4 + TextChars * 2 + 5 * 4 + 2 * BinaryUnion;
    private const int OffId = 4 + TextChars * 2, OffType = OffId + 4, OffIsPredefined = OffType + 8, OffCurrent = OffId + 20 + BinaryUnion;

    // Aufbau von NVDRS_SETTING_VALUES (pack 4)
    internal const int ValuesSize = 12 + BinaryUnion + 100 * BinaryUnion;
    private const int OffDefault = 12, OffValues = 12 + BinaryUnion;

    private const uint TypeDword = 0, TypeText = 3;

    private readonly WriteGuard _guard;
    private readonly Lock _lock = new();

    public string? Unavailable { get; }

    public NvApi(bool readOnly)
    {
        _guard = new WriteGuard(readOnly);
        Unavailable = Start();
    }

    private static string? Start()
    {
        // Nur aus System32 laden, dort legt der Treiber sie ab.
        if (!NativeLibrary.TryLoad(Path.Combine(Environment.SystemDirectory, "nvapi64.dll"), out var library)) return Tr("The Nvidia driver interface is missing.", "Die Nvidia-Treiberschnittstelle fehlt.");
        if (!NativeLibrary.TryGetExport(library, "nvapi_QueryInterface", out var query)) return Tr("The Nvidia driver interface is incomplete.", "Die Nvidia-Treiberschnittstelle ist unvollständig.");
        s_query = Marshal.GetDelegateForFunctionPointer<QueryInterface>(query);
        try
        {
            var code = Call<Plain>(0x0150E828)();
            return code == Ok ? null : Tr($"The Nvidia driver interface is not responding ({Message(code)}).", $"Die Nvidia-Treiberschnittstelle antwortet nicht ({Message(code)}).");
        }
        catch (EntryPointNotFoundException) { return Tr("The Nvidia driver interface is incomplete.", "Die Nvidia-Treiberschnittstelle ist unvollständig."); }
    }

    public DriverSetting? Get(uint id) => WithProfile((session, profile) => Read(session, profile, id));

    public void SetDword(uint id, uint value) => Write(id, TypeDword, BitConverter.GetBytes(value), value.ToString(CultureInfo.InvariantCulture));

    public void SetText(uint id, string value)
    {
        if (value.Length >= TextChars) throw new ArgumentException(Tr("The text is too long.", "Text zu lang."), nameof(value));
        Write(id, TypeText, Encoding.Unicode.GetBytes(value + "\0"), value);
    }

    private void Write(uint id, uint type, byte[] data, string expected)
    {
        _guard.Demand();
        WithProfile<object?>((session, profile) =>
        {
            using var setting = new Buffer(SettingSize, 1);
            setting.Write(OffId, id);
            setting.Write(OffType, type);
            Marshal.Copy(data, 0, setting.Pointer + OffCurrent, data.Length);
            Check(Call<ProfileSetting>(0x577DD202)(session, profile, setting.Pointer));
            Save(session);
            return null;
        });
        if (Get(id)?.Value != expected) throw new InvalidOperationException(Tr("The driver did not apply the value.", "Der Treiber hat den Wert nicht übernommen."));
    }

    public void RestoreDefault(uint id)
    {
        _guard.Demand();
        WithProfile<object?>((session, profile) =>
        {
            var code = Call<ProfileId>(0x53F0381E)(session, profile, id);
            if (code == SettingNotFound) return null;
            Check(code);
            Save(session);
            return null;
        });
    }

    public IReadOnlyList<string> AvailableValues(uint id) => Offer(id).Values;
    public string? DefaultValue(uint id) => Offer(id).Default;

    private (string? Default, IReadOnlyList<string> Values) Offer(uint id)
    {
        if (Unavailable is not null) return (null, []);
        lock (_lock)
        {
            using var values = new Buffer(ValuesSize, 1);
            var max = 100u;
            if (Call<EnumValues>(0x2EC39F90)(id, ref max, values.Pointer) != Ok) return (null, []);
            var count = Math.Min(Marshal.ReadInt32(values.Pointer, 4), 100);
            var type = (uint)Marshal.ReadInt32(values.Pointer, 8);
            return (Value(values.Pointer + OffDefault, type), Enumerable.Range(0, count).Select(i => Value(values.Pointer + OffValues + i * BinaryUnion, type)).ToList());
        }
    }

    private static DriverSetting? Read(nint session, nint profile, uint id)
    {
        using var setting = new Buffer(SettingSize, 1);
        var code = Call<ProfileIdSetting>(0x73BF8338)(session, profile, id, setting.Pointer);
        if (code == SettingNotFound) return null;
        Check(code);
        return new DriverSetting(Value(setting.Pointer + OffCurrent, (uint)Marshal.ReadInt32(setting.Pointer, OffType)), Marshal.ReadInt32(setting.Pointer, OffIsPredefined) == 0);
    }

    private static string Value(nint at, uint type) => type switch
    {
        TypeDword => ((uint)Marshal.ReadInt32(at)).ToString(CultureInfo.InvariantCulture),
        TypeText => Marshal.PtrToStringUni(at) ?? "",
        _ => throw new NotSupportedException(Tr("Unknown type of driver setting.", "Unbekannte Art von Treibereinstellung.")),
    };

    private T WithProfile<T>(Func<nint, nint, T> use)
    {
        if (Unavailable is not null) throw new InvalidOperationException(Unavailable);
        lock (_lock)
        {
            Check(Call<OutHandle>(0x0694D52E)(out var session));
            try
            {
                Check(Call<Handle>(0x375DBD6B)(session));
                Check(Call<GetProfile>(0x617BFF9F)(session, out var profile));
                return use(session, profile);
            }
            finally { Call<Handle>(0xDAD9CFF8)(session); }
        }
    }

    private static void Save(nint session) => Check(Call<Handle>(0xFCBC7E14)(session));

    private static void Check(int code)
    {
        if (code != Ok) throw new InvalidOperationException(Tr($"The Nvidia driver reports: {Message(code)}", $"Der Nvidia-Treiber meldet: {Message(code)}"));
    }

    private static string Message(int code)
    {
        var text = new byte[64];
        return Call<ErrorText>(0x6C2D048C)(code, text) == Ok ? Encoding.ASCII.GetString(text).TrimEnd('\0') : Tr($"Error {code}", $"Fehler {code}");
    }

    /// <summary>Genullter Speicher mit gesetztem Versionsfeld (Größe in den unteren 16 Bit, Version darüber).</summary>
    private sealed class Buffer : IDisposable
    {
        public nint Pointer { get; }

        public Buffer(int size, int version)
        {
            Pointer = Marshal.AllocHGlobal(size);
            unsafe { new Span<byte>((void*)Pointer, size).Clear(); }
            Write(0, (uint)(size | (version << 16)));
        }

        public void Write(int offset, uint value) => Marshal.WriteInt32(Pointer, offset, unchecked((int)value));
        public void Dispose() => Marshal.FreeHGlobal(Pointer);
    }

    private static QueryInterface? s_query;

    private static T Call<T>(uint id) where T : Delegate =>
        s_query!(id) is var p && p != 0 ? Marshal.GetDelegateForFunctionPointer<T>(p) : throw new EntryPointNotFoundException($"NVAPI 0x{id:X8}");

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate nint QueryInterface(uint id);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Plain();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int OutHandle(out nint handle);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Handle(nint handle);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int GetProfile(nint session, out nint profile);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int ProfileSetting(nint session, nint profile, nint setting);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int ProfileIdSetting(nint session, nint profile, uint id, nint setting);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int ProfileId(nint session, nint profile, uint id);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int EnumValues(uint id, ref uint max, nint values);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int ErrorText(int code, [Out] byte[] text);
}
