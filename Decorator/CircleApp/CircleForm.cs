using CircleRendering;

namespace CircleApp;

internal sealed class CircleForm : Form
{
    private const int MaximumRadius = 20;
    private readonly NumericUpDown radius = new()
    {
        Minimum = 1, Maximum = MaximumRadius, Value = 8, Width = 68, AccessibleName = "Радіус кола"
    };

    private readonly CheckBox console = new()
    {
        Text = "Консоль", AutoSize = true, Checked = true, Anchor = AnchorStyles.Left
    };

    private readonly CheckBox visual = new()
    {
        Text = "Графічне поле", AutoSize = true, Checked = true, Anchor = AnchorStyles.Left
    };

    private readonly CircleCanvas canvas = new(MaximumRadius) { Dock = DockStyle.Fill };
    private readonly Button draw = new() { Text = "Намалювати", AutoSize = true };
    private readonly Label status = new() { AutoSize = true, Padding = new Padding(0, 8, 0, 0) };

    public CircleForm()
    {
        Text = "Декоратор кола";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(700, 460);
        MinimumSize = new Size(590, 360);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 248, 251);
        ForeColor = Color.FromArgb(29, 44, 65);

        var title = new Label
        {
            Text = Text, AutoSize = true, Font = new Font(Font.FontFamily, 23, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 10)
        };
        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, WrapContents = false,
            Margin = new Padding(0, 0, 0, 10)
        };
        toolbar.Controls.AddRange(new Control[]
        {
            new Label { Text = "Радіус", AutoSize = true, Anchor = AnchorStyles.Left },
            radius, console, visual, draw
        });

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(toolbar, 0, 1);
        layout.Controls.Add(canvas, 0, 2);
        layout.Controls.Add(status, 0, 3);
        Controls.Add(layout);

        radius.ValueChanged += (_, _) => ResetPreview();
        console.CheckedChanged += (_, _) => ResetPreview();
        visual.CheckedChanged += (_, _) => ResetPreview();
        draw.Click += (_, _) => DrawCircle();
        AcceptButton = draw;
        ResetPreview();
    }

    private void ResetPreview()
    {
        canvas.ClearCircle();
        draw.Enabled = console.Checked || visual.Checked;
        status.Text = draw.Enabled ? "Натисніть «Намалювати»." : "Оберіть спосіб виведення.";
    }

    private void DrawCircle()
    {
        ICircle circle = new Circle((int)radius.Value);
        if (visual.Checked)
            circle = new VisualCircleDecorator(circle, canvas);
        if (console.Checked)
            circle = new ConsoleCircleDecorator(circle, Console.Out);

        try
        {
            var geometry = circle.Render();
            string targets = (console.Checked, visual.Checked) switch
            {
                (true, true) => "консоль і графічне поле",
                (true, false) => "консоль",
                _ => "графічне поле"
            };
            status.Text = $"Радіус {geometry.Radius} · Виведення: {targets}.";
        }
        catch (IOException error)
        {
            status.Text = $"Помилка виведення в консоль. {error.Message}";
        }
    }
}
