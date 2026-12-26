using GamingTweaker.Core.Model;

namespace GamingTweaker.Core.Engine;

/// <summary>Rückfragen während eines Durchlaufs.</summary>
public interface IInteraction
{
    /// <summary>Der Wiederherstellungspunkt klappt nicht. Trotzdem weitermachen?</summary>
    bool ContinueWithoutRestorePoint(string reason);

    /// <summary>Soll die eben gesetzte Änderung bleiben? Ohne Antwort gilt nein.</summary>
    bool KeepChange(Tweak tweak, string question);

    /// <summary>Der Wert wurde nach dem Tweak von jemand anderem geändert. Trotzdem zurücksetzen?</summary>
    bool OverwriteUserChange(string title);
}
