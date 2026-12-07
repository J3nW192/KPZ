namespace CircleRendering;

public interface ICircleSurface
{
    void DrawCircle(CircleGeometry geometry);
}

public sealed class VisualCircleDecorator(ICircle inner, ICircleSurface surface) : CircleDecorator(inner)
{
    protected override void Draw(CircleGeometry geometry) => surface.DrawCircle(geometry);
}
