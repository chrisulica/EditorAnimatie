namespace EditorAnimatie.Domain;

public abstract class Track
{
    public string Name { get; }
    protected Track(string name) => Name = name;
    public abstract double? Evaluate(int timeMs);
}
