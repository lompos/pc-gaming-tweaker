namespace GamingTweaker.Core.Model;

public sealed record PlanItem(Tweak Tweak, bool Selected, string? OptionId = null);

public sealed record TweakResult(string TweakId, string Title, TweakStatus Status, string? Detail = null);

public sealed record RunProgress(int Done, int Total, string CurrentTitle);

public sealed record RunReport(IReadOnlyList<TweakResult> Results, bool Aborted, string? RestorePointNote)
{
    public bool RestartRequired => Results.Any(r => r.Status == TweakStatus.RestartRequired);
}

public enum UndoStatus { Restored, AlreadyOriginal, KeptUserValue, Failed }

public sealed record UndoResult(string TweakId, string Title, UndoStatus Status, bool RestartRequired, string? Detail = null);
