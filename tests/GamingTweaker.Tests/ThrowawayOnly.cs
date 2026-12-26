namespace GamingTweaker.Tests;

/// <summary>Tests, die schreiben könnten, laufen ausschließlich auf einem Wegwerf-Windows bei GitHub Actions.</summary>
public static class Throwaway
{
    public static string? SkipReason =>
        Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == "true" && Environment.GetEnvironmentVariable("TWEAKER_INTEGRATION") == "1"
            ? null : "Nur auf Wegwerf-Windows bei GitHub Actions.";
}

public sealed class ThrowawayTheoryAttribute : TheoryAttribute
{
    public ThrowawayTheoryAttribute() => Skip = Throwaway.SkipReason;
}

public sealed class ThrowawayFactAttribute : FactAttribute
{
    public ThrowawayFactAttribute() => Skip = Throwaway.SkipReason;
}
