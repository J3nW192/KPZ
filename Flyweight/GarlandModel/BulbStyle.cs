namespace GarlandModel;

public enum BulbKind
{
    Amber,
    Coral,
    Mint,
    Blue
}

public sealed class BulbStyle
{
    internal BulbStyle(BulbKind kind, string name, int rgb)
    {
        Kind = kind;
        Name = name;
        Rgb = rgb;
    }

    public BulbKind Kind { get; }
    public string Name { get; }
    public int Rgb { get; }
}
