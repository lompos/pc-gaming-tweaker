using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Engine;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using GamingTweaker.Tests.Fakes;

namespace GamingTweaker.Tests;

public sealed class EngineTests : IDisposable
{
    private const string P = @"Software\Test";
    private readonly string _dir = Directory.CreateTempSubdirectory("gt-test").FullName;
    private readonly FakeSystem _sys = new();
    private readonly FakeInteraction _ui = new();

    private string BackupPath => Path.Combine(_dir, "sicherung.json");
    public void Dispose() => Directory.Delete(_dir, true);

    private TweakEngine Engine(bool dryRun = false) => new(_sys, new BackupStore(BackupPath), _ui, _ => { }, dryRun);

    private static Tweak T(string id, uint value = 1, string? name = null, EffectTiming effect = EffectTiming.Immediate,
        Func<ISystem, string?>? notApplicable = null, string? keep = null) => new()
    {
        Id = id, Title = "Tweak " + id, Description = "d", Category = TweakCategory.Windows, Rating = Rating.Recommended, Effect = effect,
        NotApplicableReason = notApplicable, KeepQuestion = keep,
        Actions = [RegistryAction.Dword(RegistryRoot.User, P, name ?? id, value)],
    };

    private TweakResult RunOne(Tweak t, bool dryRun = false) => Engine(dryRun).Run([new PlanItem(t, true)]).Results.Single();
    private object? Value(string name) => _sys.Registry.Get(RegistryRoot.User, P, name)?.Value;

    [Fact]
    public void Apply_ReadsBack_ReportsSuccess()
    {
        Assert.Equal(TweakStatus.Success, RunOne(T("A")).Status);
        Assert.Equal(1, Value("A"));
    }

    [Fact]
    public void Apply_RestartTweak_ReportsRestart() =>
        Assert.Equal(TweakStatus.RestartRequired, RunOne(T("A", effect: EffectTiming.Restart)).Status);

    [Fact]
    public void Apply_AlreadySet_WritesNothing()
    {
        _sys.Registry.Seed(RegistryRoot.User, P, "A", 1);
        Assert.Equal(TweakStatus.AlreadySet, RunOne(T("A")).Status);
        Assert.Equal(0, _sys.Registry.Writes);
        Assert.False(File.Exists(BackupPath));
    }

    [Fact]
    public void Apply_WriteSilentlyIgnored_ReportsFailed()
    {
        _sys.Registry.IgnoreWrites = true;
        Assert.Equal(TweakStatus.Failed, RunOne(T("A")).Status);
    }

    [Fact]
    public void Apply_OneThrows_OthersContinue()
    {
        _sys.Registry.OnWrite = n => { if (n == "A") throw new UnauthorizedAccessException("gesperrt"); };
        var r = Engine().Run([new PlanItem(T("A"), true), new PlanItem(T("B"), true)]).Results;
        Assert.Equal([TweakStatus.Failed, TweakStatus.Success], r.Select(x => x.Status));
        Assert.Contains("gesperrt", r[0].Detail);
    }

    [Fact]
    public void Backup_IsSavedBeforeFirstWrite()
    {
        _sys.Registry.OnWrite = _ => Assert.Contains("reg:User", File.ReadAllText(BackupPath));
        Assert.Equal(TweakStatus.Success, RunOne(T("A")).Status);
    }

    [Fact]
    public void SecondRun_KeepsOriginalValue()
    {
        _sys.Registry.Seed(RegistryRoot.User, P, "A", 7);
        RunOne(T("A", 1));
        RunOne(T("A", 2));
        Assert.Equal(2, Value("A"));
        Assert.Equal(UndoStatus.Restored, Engine().Undo(["A"], [T("A", 2)]).Single().Status);
        Assert.Equal(7, Value("A"));
    }

    [Fact]
    public void Undo_ValueWasMissing_DeletesIt()
    {
        RunOne(T("A"));
        Engine().Undo(["A"], [T("A")]);
        Assert.Null(Value("A"));
        Assert.False(_sys.Registry.KeyExists(RegistryRoot.User, P));
        Assert.Empty(new BackupStore(BackupPath).Entries);
    }

    [Theory]
    [InlineData(false, UndoStatus.KeptUserValue, 5)]
    [InlineData(true, UndoStatus.Restored, null)]
    public void Undo_ChangedByUser_AsksFirst(bool overwrite, UndoStatus expected, int? value)
    {
        RunOne(T("A"));
        _sys.Registry.Seed(RegistryRoot.User, P, "A", 5);
        _ui.Overwrite = overwrite;
        Assert.Equal(expected, Engine().Undo(["A"], [T("A")]).Single().Status);
        Assert.Equal(1, _ui.OverwriteQuestions);
        Assert.Equal(value, Value("A"));
    }

    [Fact]
    public void Undo_UnknownAction_FailsAndKeepsEntry()
    {
        RunOne(T("A"));
        Assert.Equal(UndoStatus.Failed, Engine().Undo(["A"], []).Single().Status);
        Assert.Single(new BackupStore(BackupPath).Entries);
    }

    [Fact]
    public void Backup_Corrupt_ThrowsAndKeepsFile()
    {
        File.WriteAllText(BackupPath, "{kaputt");
        Assert.Throws<BackupCorruptException>(() => new BackupStore(BackupPath).Entries);
        var r = RunOne(T("A"));
        Assert.Equal(TweakStatus.Failed, r.Status);
        Assert.Equal(0, _sys.Registry.Writes);
        Assert.Equal("{kaputt", File.ReadAllText(BackupPath));
    }

    [Fact]
    public void Undo_OtherUsersEntries_AreNotTouched()
    {
        RunOne(T("A"));
        _sys.User.Sid = "S-1-5-21-2";
        Assert.Empty(Engine().Undo(["A"], [T("A")]));
        Assert.Equal(1, Value("A"));
    }

    [Fact]
    public void DryRun_WritesNothing()
    {
        Assert.Equal(TweakStatus.WouldChange, RunOne(T("A"), dryRun: true).Status);
        Assert.Equal(0, _sys.Registry.Writes);
        Assert.Equal(0, _sys.RestorePoints.Created);
        Assert.False(File.Exists(BackupPath));
    }

    [Fact]
    public void Deselected_And_NotApplicable_AreReported()
    {
        var r = Engine().Run([new PlanItem(T("A"), false), new PlanItem(T("B", notApplicable: _ => "fehlt"), true)]).Results;
        Assert.Equal([TweakStatus.Deselected, TweakStatus.NotApplicable], r.Select(x => x.Status));
        Assert.Equal("fehlt", r[1].Detail);
        Assert.Equal(0, _sys.RestorePoints.Created);
    }

    [Fact]
    public void RestorePointFails_UserDeclines_NothingChanges()
    {
        _sys.RestorePoints.Failure = "Computerschutz aus";
        _ui.Continue = false;
        var report = Engine().Run([new PlanItem(T("A"), true)]);
        Assert.True(report.Aborted);
        Assert.Equal(0, _sys.Registry.Writes);
    }

    [Fact]
    public void KeepQuestion_Declined_RevertsChange()
    {
        _ui.Keep = false;
        var r = RunOne(T("A", keep: "Behalten?"));
        Assert.Equal(TweakStatus.Deselected, r.Status);
        Assert.Null(Value("A"));
        Assert.Empty(new BackupStore(BackupPath).Entries);
    }

    [Fact]
    public void KeepQuestion_AfterAnError_RevertsWithoutAsking()
    {
        _ui.Keep = true;
        _sys.Registry.OnWrite = n => { if (n == "B") throw new InvalidOperationException("abgelehnt"); };
        var tweak = new Tweak { Id = "T", Title = "T", Description = "", Category = TweakCategory.Windows, Rating = Rating.Optional, KeepQuestion = "Behalten?",
            Actions = [RegistryAction.Dword(RegistryRoot.User, P, "A", 1), RegistryAction.Dword(RegistryRoot.User, P, "B", 1)] };
        var r = RunOne(tweak);
        Assert.Equal(TweakStatus.Failed, r.Status);
        Assert.Contains("abgelehnt", r.Detail);
        Assert.Null(Value("A"));
    }

    [Theory]
    [InlineData("X", "Y")]
    [InlineData("Y", "X")]
    public void SharedValue_StaysUntilTheLastTweakIsUndone(string first, string last)
    {
        Tweak Make(string id) => new() { Id = id, Title = id, Description = "", Category = TweakCategory.Windows, Rating = Rating.Optional, Actions = [RegistryAction.Dword(RegistryRoot.User, P, "A", 1)] };
        Tweak[] all = [Make("X"), Make("Y")];
        Engine().Run(all.Select(t => new PlanItem(t, true)).ToList());
        Engine().Undo([first], all);
        Assert.Equal(1, Value("A"));
        Engine().Undo([last], all);
        Assert.Null(Value("A"));
        Assert.Empty(new BackupStore(BackupPath).Entries);
    }

    [Fact]
    public void EarlierTweakChangesState_LaterOneIsCheckedAgain()
    {
        _sys.Registry.Seed(RegistryRoot.User, P, "A", 1);
        _sys.Registry.OnWrite = n => { if (n == "B") _sys.Registry.Seed(RegistryRoot.User, P, "A", 0); };
        var r = Engine().Run([new PlanItem(T("B"), true), new PlanItem(T("A"), true)]).Results;
        Assert.Equal([TweakStatus.Success, TweakStatus.Success], r.Select(x => x.Status));
        Assert.Equal(1, Value("A"));
    }

    [Fact]
    public void PowerTimeout_UndoCoversAPlanAddedLater()
    {
        var action = new PowerTimeoutAction("monitor", true, Guid.Empty, Guid.Empty, 60);
        var tweak = new Tweak { Id = "W35", Title = "W35", Description = "", Category = TweakCategory.Performance, Rating = Rating.Optional, Actions = [action] };
        var other = Guid.NewGuid();
        RunOne(tweak);
        _sys.Power.Schemes[other] = "Neu";
        _sys.Power.Activate(other);
        RunOne(tweak);
        Assert.Equal(60u, _sys.Power.ReadIndex(other, true, Guid.Empty, Guid.Empty));
        Assert.Equal(UndoStatus.Restored, Engine().Undo(["W35"], [tweak]).Single().Status);
        Assert.Equal((900u, 900u), (_sys.Power.ReadIndex(other, true, Guid.Empty, Guid.Empty), _sys.Power.ReadIndex(FakePower.Balanced, true, Guid.Empty, Guid.Empty)));
        Assert.Equal(0, _ui.OverwriteQuestions);
    }

    [Fact]
    public void ApplicabilityCheckThrows_IsReportedNotFatal()
    {
        var r = Engine().Run([new PlanItem(T("A", notApplicable: _ => throw new InvalidOperationException("WMI")), true), new PlanItem(T("B"), true)]).Results;
        Assert.Equal([TweakStatus.Failed, TweakStatus.Success], r.Select(x => x.Status));
    }

    private sealed class FakeInteraction : IInteraction
    {
        public bool Continue = true, Keep = true, Overwrite;
        public int OverwriteQuestions;
        public bool ContinueWithoutRestorePoint(string reason) => Continue;
        public bool KeepChange(Tweak tweak, string question) => Keep;
        public bool OverwriteUserChange(string title) { OverwriteQuestions++; return Overwrite; }
    }
}
