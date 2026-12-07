namespace CircleRendering;

public abstract class CircleDecorator(ICircle inner) : ICircle
{
    public CircleGeometry Render()
    {
        CircleGeometry geometry = inner.Render();
        Draw(geometry);
        return geometry;
    }

    protected abstract void Draw(CircleGeometry geometry);
}
