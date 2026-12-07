using System.Drawing.Drawing2D;
using CircleRendering;

namespace CircleApp;

internal sealed class CircleCanvas : Panel, ICircleSurface
{
    private readonly int maximumRadius;
    private CircleGeometry? current;

    public CircleCanvas(int maximumRadius)
    {
        this.maximumRadius = maximumRadius;
        BackColor = Color.FromArgb(25, 38, 56);
        ForeColor = Color.FromArgb(194, 212, 232);
        DoubleBuffered = true;
        ResizeRedraw = true;
        AccessibleName = "Графічне поле для кола";
    }

    public void DrawCircle(CircleGeometry geometry)
    {
        current = geometry;
        AccessibleDescription = $"Коло радіусом {geometry.Radius}.";
        Invalidate();
    }

    public void ClearCircle()
    {
        current = null;
        AccessibleDescription = "Поле порожнє.";
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs args)
    {
        base.OnPaint(args);
        var graphics = args.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var center = new PointF(ClientSize.Width / 2f, ClientSize.Height / 2f);
        using var text = new SolidBrush(ForeColor);

        if (current is not { } geometry)
        {
            using var alignment = new StringFormat
            {
                Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center
            };
            graphics.DrawString("Поле графічного виведення", Font, text, ClientRectangle, alignment);
            return;
        }

        using var grid = new Pen(Color.FromArgb(41, 60, 84));
        const int spacing = 24;
        for (int x = (int)center.X % spacing; x < ClientSize.Width; x += spacing)
            graphics.DrawLine(grid, x, 0, x, ClientSize.Height);
        for (int y = (int)center.Y % spacing; y < ClientSize.Height; y += spacing)
            graphics.DrawLine(grid, 0, y, ClientSize.Width, y);

        float availableRadius = Math.Max(1, Math.Min(ClientSize.Width, ClientSize.Height) / 2f - 26);
        float radius = Math.Min(geometry.Radius, maximumRadius) * availableRadius / maximumRadius;
        using var fill = new SolidBrush(Color.FromArgb(102, 54, 120, 163));
        using var outline = new Pen(Color.FromArgb(113, 215, 243), 2);
        graphics.FillEllipse(fill, center.X - radius, center.Y - radius, radius * 2, radius * 2);
        graphics.DrawEllipse(outline, center.X - radius, center.Y - radius, radius * 2, radius * 2);
        graphics.DrawLine(outline, center.X, center.Y, center.X + radius, center.Y);
        graphics.FillEllipse(text, center.X - 2, center.Y - 2, 4, 4);
        graphics.DrawString($"r = {geometry.Radius}", Font, text, 12, 12);
    }
}
