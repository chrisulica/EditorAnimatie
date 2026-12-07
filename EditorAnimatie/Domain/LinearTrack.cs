namespace EditorAnimatie.Domain;

public class LinearTrack : Track
{
    public LinearTrack(string name) : base(name) { }
    public override double? Evaluate(int timeMs) => null;
}
