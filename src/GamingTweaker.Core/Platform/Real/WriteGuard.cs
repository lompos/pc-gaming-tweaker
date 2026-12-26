namespace GamingTweaker.Core.Platform.Real;

/// <summary>Sperrt im Testmodus jedes Schreiben an der Stelle, an der es passieren würde.</summary>
public sealed class WriteGuard(bool readOnly)
{
    public bool ReadOnly => readOnly;

    public void Demand()
    {
        if (readOnly) throw new InvalidOperationException(Tr("Test mode: Writing is blocked.", "Testmodus: Schreiben ist gesperrt."));
    }
}
