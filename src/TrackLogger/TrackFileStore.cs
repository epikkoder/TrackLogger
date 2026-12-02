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
}