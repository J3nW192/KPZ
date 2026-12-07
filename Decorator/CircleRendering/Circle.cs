namespace CircleRendering;

public interface ICircle
{
    CircleGeometry Render();
}

public readonly record struct CircleGeometry
{
    public CircleGeometry(int radius)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        Radius = radius;
    }

    public int Radius { get; }
}

public sealed class Circle(int radius) : ICircle
{
    private readonly CircleGeometry geometry = new(radius);

    public CircleGeometry Render() => geometry;
}
