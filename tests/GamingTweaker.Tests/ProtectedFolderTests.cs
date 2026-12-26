using System.Security.AccessControl;
using System.Security.Principal;
using GamingTweaker.Services;

namespace GamingTweaker.Tests;

public sealed class ProtectedFolderTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("gt-ordner").FullName;
    public void Dispose() => Directory.Delete(_dir, true);

    [Fact]
    public void FolderOwnedByAUser_IsRefused()
    {
        var planted = Directory.CreateDirectory(Path.Combine(_dir, "fremd"));
        var rules = planted.GetAccessControl();
        rules.SetOwner(WindowsIdentity.GetCurrent().User!);
        planted.SetAccessControl(rules);
        Assert.Contains("does not belong", Assert.Throws<InvalidOperationException>(() => ProtectedFolder.Prepare(planted.FullName)).Message);
    }

    [ThrowawayFact]
    public void OwnFolder_IsWritableForAdminsOnly()
    {
        var path = Path.Combine(_dir, "eigen");
        ProtectedFolder.Prepare(path);
        ProtectedFolder.Prepare(path);
        var rules = new DirectoryInfo(path).GetAccessControl().GetAccessRules(true, true, typeof(SecurityIdentifier)).Cast<FileSystemAccessRule>().ToList();
        Assert.Equal(3, rules.Count);
        Assert.Equal(2, rules.Count(r => r.FileSystemRights == FileSystemRights.FullControl));
        File.WriteAllText(Path.Combine(path, "x.txt"), "x");
    }
}
