using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Engine;

/// <summary>Führt Tweaks aus, liest jeden zurück und macht sie rückgängig. Ein Fehler hält die übrigen nicht auf.</summary>
public sealed class TweakEngine(ISystem system, BackupStore backup, IInteraction interaction, Action<string> log, bool dryRun = false)
{
    public RunReport Run(IReadOnlyList<PlanItem> plan, IProgress<RunProgress>? progress = null)
    {
        // Erst alles prüfen, damit ohne echte Änderung auch kein Wiederherstellungspunkt entsteht.
        var checks = plan.Select(item => (Item: item, Early: Check(item))).ToList();
        string? restoreNote = null;

        if (!dryRun && checks.Any(c => c.Early is null))
        {
            try
            {
                _ = backup.Entries;
            }
            catch (Exception ex)
            {
                log(Tr($"Backup could not be read: {ex.Message}", $"Sicherung nicht lesbar: {ex.Message}"));
                return new RunReport(checks.Select(c => c.Early ?? Result(c.Item.Tweak, TweakStatus.Failed, ex.Message)).ToList(), true, null);
            }

            try
            {
                system.RestorePoints.Create("PC Gaming Tweaker");
                restoreNote = Tr("Restore point created.", "Wiederherstellungspunkt angelegt.");
                log(restoreNote);
            }
            catch (Exception ex)
            {
                restoreNote = Tr($"No restore point: {ex.Message}", $"Kein Wiederherstellungspunkt: {ex.Message}");
                log(restoreNote);
                if (!interaction.ContinueWithoutRestorePoint(ex.Message))
                    return new RunReport(checks.Select(c => c.Early ?? Result(c.Item.Tweak, TweakStatus.Deselected, Tr("Run aborted, nothing changed.", "Durchlauf abgebrochen, nichts geändert."))).ToList(), true, restoreNote);
            }
        }

        var results = new List<TweakResult>();
        foreach (var (item, early) in checks)
        {
            progress?.Report(new RunProgress(results.Count, checks.Count, item.Tweak.Title));
            // Ein früherer Tweak kann den Zustand geändert haben, etwa durch einen anderen Energieplan.
            var state = early is { Status: TweakStatus.AlreadySet } && !dryRun ? Check(item) : early;
            var result = state ?? (dryRun ? Result(item.Tweak, TweakStatus.WouldChange) : ApplyOne(item));
            if (!dryRun && result.Status is TweakStatus.AlreadySet or TweakStatus.Success or TweakStatus.RestartRequired) result = Claim(item, result);
            results.Add(result);
            log($"[{result.TweakId}] {result.Title}: {result.Status.Text()}{(result.Detail is null ? "" : " – " + result.Detail)}");
        }
        progress?.Report(new RunProgress(checks.Count, checks.Count, Tr("Done", "Fertig")));
        return new RunReport(results, false, restoreNote);
    }

    private TweakResult? Check(PlanItem item)
    {
        var tweak = item.Tweak;
        if (!item.Selected) return Result(tweak, TweakStatus.Deselected);
        try
        {
            if (tweak.WhyNotApplicable(system, item.OptionId) is { } reason) return Result(tweak, TweakStatus.NotApplicable, reason);
            var actions = tweak.ActionsFor(item.OptionId);
            if (actions.Count == 0) return Result(tweak, TweakStatus.NotApplicable, Tr("There is nothing to configure here.", "Hier gibt es nichts einzustellen."));
            return actions.All(a => a.IsApplied(system)) ? Result(tweak, TweakStatus.AlreadySet, tweak.VerificationNote) : null;
        }
        catch (Exception ex)
        {
            return Result(tweak, TweakStatus.Failed, Tr("Could not check: ", "Prüfung nicht möglich: ") + Explain(ex));
        }
    }

    private TweakResult Claim(PlanItem item, TweakResult result)
    {
        try
        {
            backup.Claim(system.User.Sid, item.Tweak.ActionsFor(item.OptionId).Select(a => a.Key).ToList(), new BackupOwner(item.Tweak.Id, item.Tweak.Title));
            return result;
        }
        catch (Exception ex)
        {
            return result with { Detail = Tr($"{result.Detail} The backup could not be updated with this entry: {Explain(ex)}", $"{result.Detail} Die Sicherung ließ sich nicht ergänzen: {Explain(ex)}").Trim() };
        }
    }

    private TweakResult ApplyOne(PlanItem item)
    {
        var tweak = item.Tweak;
        var sid = system.User.Sid;
        List<(ITweakAction Action, Snapshot Before)> pending;
        HashSet<string> firstTime;

        try
        {
            pending = tweak.ActionsFor(item.OptionId).Where(a => !a.IsApplied(system)).Select(a => (a, a.Read(system))).ToList();
            firstTime = pending.Where(p => backup.Find(sid, p.Action.Key) is null).Select(p => p.Action.Key).ToHashSet();
            backup.Record(pending.Select(p => new BackupEntry(tweak.Id, tweak.Title, p.Action.Key, sid, p.Before, null, DateTimeOffset.Now)));
        }
        catch (Exception ex)
        {
            return Result(tweak, TweakStatus.Failed, Tr("The original values could not be backed up, so nothing was changed: ", "Ausgangswerte ließen sich nicht sichern, deshalb nichts geändert: ") + Explain(ex));
        }

        var errors = new List<string>();
        foreach (var (action, before) in pending)
        {
            log(Tr($"[{tweak.Id}] {action.Key}: before {Show(before)}", $"[{tweak.Id}] {action.Key}: vorher {Show(before)}"));
            try
            {
                action.Apply(system);
                if (!action.IsApplied(system)) errors.Add(Tr("The value was not set in the system as expected after applying it.", "Der Wert steht nach dem Setzen nicht so im System wie erwartet."));
            }
            catch (Exception ex)
            {
                errors.Add(Explain(ex));
            }
        }

        // Bei Änderungen, die man sehen muss, bleibt nach einem Fehler nichts halb gesetzt.
        if (tweak.KeepQuestion is { } question && (errors.Count > 0 || !interaction.KeepChange(tweak, question)))
            return Revert(tweak, pending, firstTime, sid, errors);

        var applied = new Dictionary<string, Snapshot>();
        var unchanged = new List<string>();
        foreach (var (action, before) in pending)
        {
            try
            {
                if (firstTime.Contains(action.Key) && action.Matches(system, before)) unchanged.Add(action.Key);
                else
                {
                    var now = action.Read(system);
                    applied[action.Key] = now;
                    log(Tr($"[{tweak.Id}] {action.Key}: after {Show(now)}", $"[{tweak.Id}] {action.Key}: nachher {Show(now)}"));
                }
            }
            catch (Exception ex)
            {
                errors.Add(Explain(ex));
            }
        }

        try { backup.Update(sid, applied, unchanged); }
        catch (Exception ex) { errors.Add(Tr("The backup could not be updated. ", "Die Sicherung ließ sich nicht aktualisieren. ") + Explain(ex)); }

        if (errors.Count > 0)
        {
            var partial = pending.Count > 1 && errors.Count < pending.Count ? Tr("Only partially set. ", "Nur teilweise gesetzt. ") : "";
            return Result(tweak, TweakStatus.Failed, partial + string.Join(" ", errors.Distinct()));
        }

        var note = tweak.Effect switch
        {
            EffectTiming.SignOut => Tr("Takes effect after the next sign-in.", "Wirkt nach dem nächsten Anmelden."),
            EffectTiming.GameRestart => Tr("Restart running games.", "Laufende Spiele neu starten."),
            _ => null,
        };
        var detail = string.Join(" ", new[] { note, tweak.VerificationNote }.Where(x => x is not null));
        return Result(tweak, tweak.Effect == EffectTiming.Restart ? TweakStatus.RestartRequired : TweakStatus.Success, detail.Length == 0 ? null : detail);
    }

    private TweakResult Revert(Tweak tweak, List<(ITweakAction Action, Snapshot Before)> pending, HashSet<string> firstTime, string sid, IReadOnlyList<string> cause)
    {
        var errors = new List<string>();
        foreach (var (action, before) in Enumerable.Reverse(pending))
        {
            try
            {
                action.Restore(system, before);
                if (!action.Matches(system, before)) errors.Add(Tr("Restore was not confirmed.", "Zurückstellen nicht bestätigt."));
                else if (firstTime.Contains(action.Key)) backup.Remove(sid, action.Key);
            }
            catch (Exception ex)
            {
                errors.Add(Explain(ex));
            }
        }
        if (cause.Count > 0)
            return Result(tweak, TweakStatus.Failed, string.Join(" ", cause.Distinct()) + (errors.Count == 0 ? Tr(" Everything was restored.", " Alles wurde zurückgestellt.") : Tr(" Restore failed. ", " Zurückstellen fehlgeschlagen. ") + string.Join(" ", errors.Distinct())));
        return errors.Count == 0
            ? Result(tweak, TweakStatus.Deselected, Tr("Not confirmed, so restored.", "Nicht bestätigt, deshalb zurückgestellt."))
            : Result(tweak, TweakStatus.Failed, Tr("Restore failed. ", "Zurückstellen fehlgeschlagen. ") + string.Join(" ", errors.Distinct()));
    }

    /// <summary>Stellt die gesicherten Ausgangswerte des angemeldeten Benutzers wieder her.</summary>
    public IReadOnlyList<UndoResult> Undo(IReadOnlyCollection<string> tweakIds, IReadOnlyList<Tweak> catalog)
    {
        if (dryRun) throw new InvalidOperationException(Tr("Nothing is restored in test mode.", "Im Testmodus wird nichts zurückgesetzt."));
        var sid = system.User.Sid;
        var results = new List<UndoResult>();
        var groups = backup.Entries.Where(e => e.UserSid == sid).Reverse()
            .SelectMany(e => e.Owners.Where(o => tweakIds.Contains(o.TweakId)).Select(o => (Owner: o, Entry: e))).GroupBy(x => x.Owner.TweakId).ToList();

        foreach (var group in groups)
        {
            var tweak = catalog.FirstOrDefault(t => t.Id == group.Key);
            var title = tweak?.Title ?? group.First().Owner.Title;
            // Gemeinsam genutzte Werte können unter einem anderen Tweak liegen, deshalb im ganzen Katalog suchen.
            var restored = 0;
            var kept = 0;
            var errors = new List<string>();
            var shared = false;
            var done = new List<string>();
            bool? overwrite = null;

            foreach (var (_, entry) in group)
            {
                try
                {
                    if (backup.Release(sid, entry.ActionKey, group.Key)) { shared = true; continue; }
                    var action = (tweak?.AllActions ?? []).Concat(catalog.SelectMany(t => t.AllActions))
                        .FirstOrDefault(a => string.Equals(a.Key, entry.ActionKey, StringComparison.OrdinalIgnoreCase))
                        ?? throw new InvalidOperationException(Tr("The device or feature is no longer available here.", "Das Gerät oder die Funktion ist hier nicht mehr vorhanden."));

                    if (action.Matches(system, entry.Original))
                    {
                        done.Add(entry.ActionKey);
                        continue;
                    }
                    if (entry.Applied is null || !action.Matches(system, entry.Applied))
                    {
                        overwrite ??= interaction.OverwriteUserChange(title);
                        if (overwrite == false) { kept++; continue; }
                    }
                    action.Restore(system, entry.Original);
                    if (!action.Matches(system, entry.Original))
                        throw new InvalidOperationException(Tr("The old value is not set in the system after restoring.", "Der alte Wert steht nach dem Zurücksetzen nicht im System."));
                    done.Add(entry.ActionKey);
                    restored++;
                    log(Tr($"[{entry.TweakId}] {entry.ActionKey}: back to {Show(entry.Original)}", $"[{entry.TweakId}] {entry.ActionKey}: zurück auf {Show(entry.Original)}"));
                }
                catch (Exception ex)
                {
                    errors.Add(Explain(ex));
                }
            }

            try { backup.Remove(sid, done); }
            catch (Exception ex) { errors.Add(Tr("The backup could not be updated. ", "Die Sicherung ließ sich nicht aktualisieren. ") + Explain(ex)); }

            var status = errors.Count > 0 ? UndoStatus.Failed : kept > 0 ? UndoStatus.KeptUserValue
                : restored > 0 || shared ? UndoStatus.Restored : UndoStatus.AlreadyOriginal;
            var result = new UndoResult(group.Key, title, status, restored > 0 && tweak?.Effect == EffectTiming.Restart,
                errors.Count > 0 ? string.Join(" ", errors.Distinct()) : shared ? Tr("One value stays because another tweak needs it too.", "Einen Wert behält ein anderer Tweak, der ihn auch braucht.") : null);
            results.Add(result);
            log(Tr($"Undo [{result.TweakId}] {result.Title}: {result.Status}{(result.Detail is null ? "" : " – " + result.Detail)}", $"Rückgängig [{result.TweakId}] {result.Title}: {result.Status}{(result.Detail is null ? "" : " – " + result.Detail)}"));
        }
        return results;
    }

    private static TweakResult Result(Tweak tweak, TweakStatus status, string? detail = null) => new(tweak.Id, tweak.Title, status, detail);

    private static string Show(Snapshot s) => s.Exists ? $"{s.Kind} {s.Data}".Trim() : Tr("not present", "nicht vorhanden");

    private static string Explain(Exception ex) => ex switch
    {
        UnauthorizedAccessException or System.Security.SecurityException => Tr("Windows denied access. ", "Windows verweigert den Zugriff. ") + ex.Message,
        _ => ex.Message,
    };
}
