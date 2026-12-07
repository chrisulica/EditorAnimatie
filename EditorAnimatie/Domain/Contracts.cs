namespace EditorAnimatie.Domain;

public enum TrackType
{
    Step = 1,
    Linear = 2
}

public record PreviewRow(int TimeMs, IReadOnlyDictionary<string, double?> TrackValues);

public interface IConsoleWrapper
{
    void Write(string text);
    void WriteLine(string text = "");
    void WriteError(string message);
    string ReadLine();
}

public interface IStorageService
{
    Task SaveClipsAsync(IEnumerable<Clip> clips, CancellationToken cancellationToken = default);
    Task<List<Clip>> LoadClipsAsync(CancellationToken cancellationToken = default);
}
