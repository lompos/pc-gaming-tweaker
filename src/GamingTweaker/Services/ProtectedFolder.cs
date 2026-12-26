using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;

namespace GamingTweaker.Services;

/// <summary>
/// Ordner für Sicherung und Protokolle. Die Sicherung wird mit Adminrechten zurückgespielt, deshalb dürfen nur
/// Administratoren sie ändern, und ein Ordner, den vorher jemand anderes angelegt hat, wird nicht benutzt.
/// </summary>
internal static class ProtectedFolder
{
    private static readonly SecurityIdentifier Admins = new(WellKnownSidType.BuiltinAdministratorsSid, null);
    private static readonly SecurityIdentifier LocalSystem = new(WellKnownSidType.LocalSystemSid, null);

    public static void Prepare(string path)
    {
        var folder = new DirectoryInfo(path);
        if (!folder.Exists)
        {
            folder.Create(Rules());
            folder.Refresh();
        }
        // Auch nach dem Anlegen prüfen, falls jemand schneller war.
        var owner = folder.GetAccessControl(AccessControlSections.Owner).GetOwner(typeof(SecurityIdentifier));
        if (folder.Attributes.HasFlag(FileAttributes.ReparsePoint) || (!Admins.Equals(owner) && !LocalSystem.Equals(owner)))
            throw new InvalidOperationException(Tr($"The folder {path} does not belong to this program. Rename or delete it, then try again. Nothing was changed.",
                $"Der Ordner {path} gehört nicht diesem Programm. Benenne ihn um oder lösche ihn, dann versuch es noch einmal. Es wurde nichts geändert."));
        folder.SetAccessControl(Rules());
    }

    private static DirectorySecurity Rules()
    {
        var rules = new DirectorySecurity();
        rules.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
        const InheritanceFlags all = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
        foreach (var (who, rights) in new[]
                 {
                     (Admins, FileSystemRights.FullControl), (LocalSystem, FileSystemRights.FullControl),
                     (new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), FileSystemRights.ReadAndExecute),
                 }) rules.AddAccessRule(new(who, rights, all, PropagationFlags.None, AccessControlType.Allow));
        rules.SetOwner(Admins);
        return rules;
    }
}
