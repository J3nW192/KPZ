using System.Text;

namespace CircleRendering;

public sealed class ConsoleCircleDecorator(ICircle inner, TextWriter output) : CircleDecorator(inner)
{
    protected override void Draw(CircleGeometry geometry)
    {
        // Console characters are typically about twice as tall as they are wide.
        int radius = Math.Min(geometry.Radius, 20);
        var drawing = new StringBuilder();
        drawing.AppendLine($"Circle (radius: {geometry.Radius})");

        for (int y = -radius; y <= radius; y++)
        {
            var row = new StringBuilder(4 * radius + 1);
            for (int x = -2 * radius; x <= 2 * radius; x++)
            {
                double distance = Math.Sqrt(y * y + x * x / 4.0);
                row.Append(Math.Abs(distance - radius) <= 0.48 ? '*' : ' ');
            }
            drawing.AppendLine(row.ToString().TrimEnd());
        }

        output.Write(drawing.ToString());
    }
}
