using System.Text.Json;

namespace TrackLogger;

public readonly record struct AddResult(int Added, int Skipped);

public sealed class TrackFileStore(string path)
{
    public async Task<IReadOnlyList<Track>> LoadAsync(CancellationToken ct)
    {
        if (!File.Exists(path))
            return [];

        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<List<Track>>(stream, Json.Options, ct) ?? [];
    }

    public async Task<AddResult> AddNewAsync(IEnumerable<Track> incoming, CancellationToken ct)
    {
        var tracks = new List<Track>(await LoadAsync(ct));
        var knownIds = tracks.Select(t => t.TrackId).ToHashSet();

        int added = 0, skipped = 0;
        foreach (var track in incoming)
        {
            if (knownIds.Add(track.TrackId))
            {
                tracks.Add(track);
                added++;
            }
            else
            {
                skipped++;
            }
        }

        if (added > 0)
            await SaveAsync(tracks, ct);

        return new AddResult(added, skipped);
    }

    private async Task SaveAsync(List<Track> tracks, CancellationToken ct)
    {
        var tempPath = path + ".tmp";
        await using (var stream = File.Create(tempPath))
        {
            await JsonSerializer.SerializeAsync(stream, tracks, Json.Options, ct);
        }
        File.Move(tempPath, path, overwrite: true);
    }
}