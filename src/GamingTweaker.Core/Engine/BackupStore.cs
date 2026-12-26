using System.Text.Json;
using System.Text.Json.Serialization;
using GamingTweaker.Core.Model;

namespace GamingTweaker.Core.Engine;

/// <param name="Original">Wert vor dem allerersten Eingriff dieses Programms.</param>
/// <param name="Applied">Wert, den das Programm zuletzt gesetzt hat; null, solange das nicht bestätigt ist.</param>
/// <param name="Others">Weitere Tweaks, die denselben Wert brauchen. Erst der letzte stellt ihn zurück.</param>
public sealed record BackupEntry(string TweakId, string Title, string ActionKey, string UserSid, Snapshot Original, Snapshot? Applied, DateTimeOffset Time,
    IReadOnlyList<BackupOwner>? Others = null)
{
    [JsonIgnore] public IEnumerable<BackupOwner> Owners => (Others ?? []).Prepend(new BackupOwner(TweakId, Title));
}

public sealed record BackupOwner(string TweakId, string Title);

/// <summary>Dauerhafte Sicherung der Ausgangswerte. Jede Änderung wird sofort und in einem Schritt auf die Platte geschrieben.</summary>
public sealed class BackupStore(string path)
{
    private sealed record FileContent(int Version, List<BackupEntry> Entries);

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    private List<BackupEntry>? _entries;

    public string FilePath => path;

    public IReadOnlyList<BackupEntry> Entries => Load();

    /// <summary>Nimmt neue Ausgangswerte auf. Vorhandene bleiben unangetastet, damit immer der erste Stand erhalten bleibt.</summary>
    public void Record(IEnumerable<BackupEntry> entries)
    {
        var next = Load().ToList();
        foreach (var entry in entries)
            if (!next.Any(e => Same(e, entry.UserSid, entry.ActionKey)))
                next.Add(entry);
        Save(next);
    }

    /// <summary>Merkt vor, dass auch dieser Tweak die schon gesicherten Werte braucht.</summary>
    public void Claim(string sid, IReadOnlyCollection<string> actionKeys, BackupOwner owner)
    {
        bool Missing(BackupEntry e) => actionKeys.Any(k => Same(e, sid, k)) && e.Owners.All(o => o.TweakId != owner.TweakId);
        if (Load().Any(Missing)) Save(Load().Select(e => Missing(e) ? e with { Others = [.. e.Others ?? [], owner] } : e).ToList());
    }

    /// <summary>Gibt den Wert für diesen Tweak frei. false, wenn ihn kein anderer mehr braucht.</summary>
    public bool Release(string sid, string actionKey, string tweakId)
    {
        if (Find(sid, actionKey) is not { } entry) return false;
        var rest = entry.Owners.Where(o => o.TweakId != tweakId).ToList();
        if (rest.Count == 0) return false;
        Save(Load().Select(e => Same(e, sid, actionKey) ? e with { TweakId = rest[0].TweakId, Title = rest[0].Title, Others = rest.Skip(1).ToList() } : e).ToList());
        return true;
    }

    /// <summary>Hält fest, was gesetzt wurde, und verwirft Einträge, die nicht mehr nötig sind. Schreibt nur einmal auf die Platte.</summary>
    public void Update(string sid, IReadOnlyDictionary<string, Snapshot> applied, IReadOnlyCollection<string> remove)
    {
        if (applied.Count == 0 && remove.Count == 0) return;
        Save(Load().Where(e => !remove.Any(k => Same(e, sid, k)))
            .Select(e => applied.Keys.FirstOrDefault(k => Same(e, sid, k)) is { } key ? e with { Applied = applied[key], Time = DateTimeOffset.Now } : e).ToList());
    }

    public void Remove(string sid, params IReadOnlyCollection<string> actionKeys) => Update(sid, new Dictionary<string, Snapshot>(), actionKeys);

    public BackupEntry? Find(string sid, string actionKey) => Load().FirstOrDefault(e => Same(e, sid, actionKey));

    private static bool Same(BackupEntry e, string sid, string key) =>
        e.UserSid == sid && string.Equals(e.ActionKey, key, StringComparison.OrdinalIgnoreCase);

    private List<BackupEntry> Load()
    {
        if (_entries is not null) return _entries;
        if (!File.Exists(path)) return _entries = [];
        try
        {
            var content = JsonSerializer.Deserialize<FileContent>(File.ReadAllText(path))
                          ?? throw new JsonException(Tr("The file is empty.", "Datei ist leer."));
            return _entries = content.Entries ?? throw new JsonException(Tr("Entries are missing.", "Einträge fehlen."));
        }
        catch (JsonException ex)
        {
            throw new BackupCorruptException(path, ex);
        }
    }

    private void Save(List<BackupEntry> entries)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temp = path + ".neu";
        using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            JsonSerializer.Serialize(stream, new FileContent(1, entries), Json);
            stream.Flush(flushToDisk: true);
        }
        File.Move(temp, path, overwrite: true);
        _entries = entries;
    }
}

public sealed class BackupCorruptException(string path, Exception inner)
    : Exception(Tr($"The backup file is damaged. It will not be overwritten, and nothing will be changed without a backup: {path}", $"Die Sicherungsdatei ist beschädigt. Sie wird nicht überschrieben, und ohne Sicherung wird nichts geändert: {path}"), inner);
