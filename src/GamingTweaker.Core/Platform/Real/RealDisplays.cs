using System.Runtime.InteropServices;

namespace GamingTweaker.Core.Platform.Real;

public sealed class RealDisplays(WriteGuard guard) : IDisplays
{
    private const int CurrentSettings = -1;
    private const uint Interlaced = 2;

    public HardwareScheduling? Scheduling => GpuScheduling.Read();

    public IReadOnlyList<DisplayMode> Current()
    {
        var result = new List<DisplayMode>();
        for (uint i = 0; ; i++)
        {
            var adapter = NewDevice();
            if (!EnumDisplayDevices(null, i, ref adapter, 0)) return result;
            if ((adapter.StateFlags & 1) == 0) continue; // nicht Teil des Desktops
            var now = NewMode();
            if (!EnumDisplaySettings(adapter.DeviceName, CurrentSettings, ref now) || now.Frequency <= 1) continue;

            var best = now.Frequency;
            for (var m = 0; ; m++)
            {
                var mode = NewMode();
                if (!EnumDisplaySettings(adapter.DeviceName, m, ref mode)) break;
                if (mode.Width == now.Width && mode.Height == now.Height && mode.BitsPerPixel == now.BitsPerPixel && (mode.DisplayFlags & Interlaced) == 0)
                    best = Math.Max(best, mode.Frequency);
            }
            var monitor = NewDevice();
            var name = EnumDisplayDevices(adapter.DeviceName, 0, ref monitor, 0) ? monitor.DeviceString : adapter.DeviceName;
            result.Add(new DisplayMode(adapter.DeviceName, name, (int)now.Width, (int)now.Height, (int)now.BitsPerPixel, (int)now.Frequency, (int)best));
        }
    }

    public void SetHertz(string device, int hertz)
    {
        guard.Demand();
        var mode = NewMode();
        if (!EnumDisplaySettings(device, CurrentSettings, ref mode)) throw new InvalidOperationException(Tr("The monitor is no longer connected.", "Der Monitor ist nicht mehr angeschlossen."));
        mode.Frequency = (uint)hertz;
        mode.Fields = 0x00040000 | 0x00080000 | 0x00100000 | 0x00400000; // Farbtiefe, Breite, Höhe, Frequenz
        var test = ChangeDisplaySettingsEx(device, ref mode, 0, 2, 0);
        if (test != 0) throw new InvalidOperationException(Tr($"The driver rejected {hertz} Hz (code {test}).", $"Der Treiber lehnt {hertz} Hz ab (Code {test})."));
        var result = ChangeDisplaySettingsEx(device, ref mode, 0, 1, 0);
        if (result != 0) throw new InvalidOperationException(Tr($"Could not set {hertz} Hz (code {result}).", $"{hertz} Hz ließen sich nicht setzen (Code {result})."));
    }

    private static DevMode NewMode() => new() { DeviceName = "", FormName = "", Size = (ushort)Marshal.SizeOf<DevMode>() };
    private static DisplayDevice NewDevice() => new() { Size = Marshal.SizeOf<DisplayDevice>(), DeviceName = "", DeviceString = "", DeviceId = "", DeviceKey = "" };

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DisplayDevice
    {
        public int Size;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceString;
        public uint StateFlags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceId;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceKey;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DevMode
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        public ushort SpecVersion, DriverVersion, Size, DriverExtra;
        public uint Fields;
        public int PositionX, PositionY;
        public uint Orientation, FixedOutput;
        public short Color, Duplex, YResolution, TrueType, Collate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string FormName;
        public ushort LogPixels;
        public uint BitsPerPixel, Width, Height, DisplayFlags, Frequency;
        public uint IcmMethod, IcmIntent, MediaType, DitherType, Reserved1, Reserved2, PanningWidth, PanningHeight;
    }

    [DllImport("user32.dll", EntryPoint = "EnumDisplayDevicesW", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplayDevices(string? device, uint index, ref DisplayDevice info, uint flags);
    [DllImport("user32.dll", EntryPoint = "EnumDisplaySettingsW", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplaySettings(string device, int mode, ref DevMode info);
    [DllImport("user32.dll", EntryPoint = "ChangeDisplaySettingsExW", CharSet = CharSet.Unicode)]
    private static extern int ChangeDisplaySettingsEx(string device, ref DevMode mode, nint window, uint flags, nint param);
}
