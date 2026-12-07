namespace GarlandModel;

public sealed class BulbPlacement
{
    internal BulbPlacement(int position, BulbStyle style)
    {
        Position = position;
        Style = style;
    }

    public int Position { get; }
    public BulbStyle Style { get; }
    public bool IsOn { get; private set; } = true;

    public void Toggle() => IsOn = !IsOn;
}
