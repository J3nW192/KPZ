using System.Drawing.Drawing2D;
using GarlandModel;

namespace GarlandApp;

internal sealed class GarlandCanvas : ScrollableControl
{
    private const int CellWidth = 54;
    private const int CellHeight = 66;
    private const int Inset = 14;

    private IReadOnlyList<BulbPlacement> placements = Array.Empty<BulbPlacement>();
    private int selectedIndex = -1;

    public GarlandCanvas()
    {
        AutoScroll = true;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(17, 27, 44);
        ForeColor = Color.FromArgb(212, 226, 246);
        AccessibleName = "Схема гірлянди";
    }

    public event Action<int>? BulbClicked;

    internal int Columns => Math.Max(1, (ClientSize.Width - 2 * Inset - SystemInformation.VerticalScrollBarWidth) / CellWidth);

    public void SetPlacements(IReadOnlyList<BulbPlacement> value)
    {
        placements = value;
        selectedIndex = -1;
        AutoScrollPosition = Point.Empty;
        UpdateScrolling();
        Invalidate();
    }

    public void SelectBulb(int index)
    {
        selectedIndex = index;
        int top = GetCell(index).Y;
        int scroll = -AutoScrollPosition.Y;
        if (top < scroll)
            AutoScrollPosition = new Point(0, top);
        else if (top + CellHeight > scroll + ClientSize.Height)
            AutoScrollPosition = new Point(0, top + CellHeight - ClientSize.Height);

        Invalidate();
    }

    protected override void OnResize(EventArgs args)
    {
        base.OnResize(args);
        UpdateScrolling();
    }

    protected override void OnMouseClick(MouseEventArgs args)
    {
        base.OnMouseClick(args);
        if (args.Button != MouseButtons.Left)
            return;

        var point = new Point(args.X - AutoScrollPosition.X, args.Y - AutoScrollPosition.Y);
        for (int index = 0; index < placements.Count; index++)
        {
            if (GetCell(index).Contains(point))
            {
                BulbClicked?.Invoke(index);
                break;
            }
        }
    }

    protected override void OnPaint(PaintEventArgs args)
    {
        base.OnPaint(args);
        var graphics = args.Graphics;
        graphics.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var wire = new Pen(Color.FromArgb(105, 129, 154), 2);
        using var socket = new SolidBrush(Color.FromArgb(171, 187, 203));
        using var label = new SolidBrush(ForeColor);
        using var selection = new Pen(Color.White, 1);
        using var centered = new StringFormat { Alignment = StringAlignment.Center };

        var centers = Enumerable.Range(0, placements.Count).Select(GetCell)
            .Select(cell => new Point(cell.X + cell.Width / 2, cell.Y + 12)).ToArray();
        if (centers.Length > 1)
            graphics.DrawLines(wire, centers);

        for (int index = 0; index < placements.Count; index++)
        {
            var bulb = placements[index];
            var cell = GetCell(index);
            var center = centers[index];
            Color color = Color.FromArgb(unchecked((int)0xFF000000) | bulb.Style.Rgb);
            if (index == selectedIndex)
                graphics.DrawRectangle(selection, Rectangle.Inflate(cell, -3, -2));

            if (bulb.IsOn)
            {
                using var glow = new SolidBrush(Color.FromArgb(45, color));
                graphics.FillEllipse(glow, center.X - 16, center.Y + 1, 32, 34);
            }

            graphics.FillRectangle(socket, center.X - 5, center.Y, 10, 7);
            using var glass = new SolidBrush(bulb.IsOn ? color : Color.FromArgb(41, 55, 74));
            using var outline = new Pen(color);
            var shape = new Rectangle(center.X - 9, center.Y + 7, 18, 21);
            graphics.FillEllipse(glass, shape);
            graphics.DrawEllipse(outline, shape);
            graphics.DrawString(bulb.Position.ToString(), Font, label, center.X, cell.Y + 43, centered);
        }
    }

    internal Rectangle GetCell(int index)
    {
        int columns = Columns;
        int row = index / columns;
        int offset = index % columns;
        int column = row % 2 == 0 ? offset : columns - 1 - offset;
        return new Rectangle(Inset + column * CellWidth, Inset + row * CellHeight, CellWidth, CellHeight);
    }

    private void UpdateScrolling()
    {
        int rows = (placements.Count + Columns - 1) / Columns;
        AutoScrollMinSize = new Size(0, 2 * Inset + rows * CellHeight);
    }
}
