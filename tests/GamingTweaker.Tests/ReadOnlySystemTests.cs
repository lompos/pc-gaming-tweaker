using System.Reflection;
using GamingTweaker.Core.Platform;
using GamingTweaker.Core.Platform.Real;

namespace GamingTweaker.Tests;

/// <summary>Läuft gegen das echte Windows. Die Prüfung der Schreibsperre läuft nur auf Wegwerf-Windows, falls die Sperre eine Lücke hat.</summary>
public class ReadOnlySystemTests
{
    private static readonly RealSystem System = new(readOnly: true);

    public static TheoryData<string> Areas() => [.. typeof(ISystem).GetProperties()
        .Where(p => p.PropertyType != typeof(IUserContext) && p.PropertyType != typeof(INvidiaSettings) && p.PropertyType != typeof(IAmdSettings))
        .Select(p => p.Name)];

    [ThrowawayTheory, MemberData(nameof(Areas))]
    public void DryRun_AnyWrite_Throws(string area)
    {
        var part = typeof(ISystem).GetProperty(area)!;
        var writers = part.PropertyType.GetMethods().Where(m => m.ReturnType == typeof(void)).ToList();
        Assert.NotEmpty(writers);
        foreach (var method in writers)
        {
            var args = method.GetParameters().Select(p => p.ParameterType == typeof(string) ? "" : p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null).ToArray();
            var ex = Assert.Throws<TargetInvocationException>(() => method.Invoke(part.GetValue(System), args));
            Assert.Contains("Test mode", ex.InnerException!.Message);
        }
    }

    [Fact]
    public void Reads_WorkWithoutAdminRights()
    {
        Assert.StartsWith("S-1-5-", System.User.Sid);
        Assert.True(Directory.Exists(System.User.LocalAppData));
        Assert.True(System.Registry.KeyExists(RegistryRoot.User, "Software"));
        Assert.NotNull(System.Registry.Get(RegistryRoot.Machine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion", "CurrentBuild"));
        Assert.True(System.Power.SchemeExists(System.Power.ActiveScheme));
        Assert.False(string.IsNullOrEmpty(System.Power.SchemeName(System.Power.ActiveScheme)));
        foreach (var effect in Enum.GetValues<UiEffect>()) _ = System.Ui.Get(effect);
        _ = System.Ui.Mouse;
        Assert.NotNull(System.Services.Get("EventLog"));
        Assert.Null(System.Services.Get("GibtEsNicht"));
        Assert.All(System.Displays.Current(), d => Assert.True(d.MaxHertz >= d.Hertz && d.Width > 0));
        _ = System.Network.Physical();
        _ = System.WindowsUpdate.MicrosoftUpdateRegistered;
    }

    [Theory]
    [InlineData("useplatformclock        Yes\r\nidentifier   {current}\r\n", "yes")]
    [InlineData("Bezeichner              {current}\r\nuseplatformclock        Ja\r\n", "yes")]
    [InlineData("tscsyncpolicy           Enhanced\r\n", null)]
    public void BootConfig_ParsesLocalizedOutput(string output, string? expected) =>
        Assert.Equal(expected, RealBootConfig.Parse(output).GetValueOrDefault("useplatformclock"));
}
