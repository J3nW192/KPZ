using GarlandModel;

namespace GarlandApp;

internal sealed class GarlandForm : Form
{
    private readonly BulbFactory factory = new();
    private readonly GarlandGenerator generator;
    private IReadOnlyList<BulbPlacement> placements = Array.Empty<BulbPlacement>();

    private readonly GarlandCanvas canvas = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 0, 3) };
    private readonly NumericUpDown length = new() { Minimum = 1, Maximum = 120, Value = 24, Width = 68, AccessibleName = "Кількість лампочок" };
    private readonly NumericUpDown position = new() { Minimum = 1, Maximum = 24, Width = 68, AccessibleName = "Номер лампочки" };
    private readonly ComboBox order = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 155, AccessibleName = "Порядок кольорів" };
    private readonly Label totals = new() { AutoSize = true, Padding = new Padding(0, 4, 0, 3) };
    private readonly Label selected = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Button toggle = new() { Text = "Вимкнути", AutoSize = true, MinimumSize = new Size(98, 0) };

    public GarlandForm()
    {
        generator = new GarlandGenerator(factory);
        Text = "Генератор гірлянд";
        ClientSize = new Size(940, 525);
        MinimumSize = new Size(840, 425);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10);
        ForeColor = Color.FromArgb(27, 43, 63);
        BackColor = Color.FromArgb(246, 248, 251);

        var heading = new Label
        {
            Text = Text, AutoSize = true, Font = new Font(Font.FontFamily, 23, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 10)
        };
        order.Items.AddRange(new object[] { "Повторюваний", "Випадковий" });
        order.SelectedIndex = 0;
        var generate = new Button
        {
            Text = "Згенерувати", AutoSize = true, FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 72, 117), ForeColor = Color.White
        };

        var toolbar = CreateRow();
        toolbar.Controls.AddRange(new Control[]
        {
            RowLabel("Лампочки"), length, RowLabel("Порядок"), order, generate
        });

        var legend = CreateRow();
        foreach (var style in factory.Styles)
        {
            var chip = new Panel
            {
                BackColor = Color.FromArgb(unchecked((int)0xFF000000) | style.Rgb), BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(13, 13), Anchor = AnchorStyles.Left, Margin = new Padding(3, 0, 2, 0)
            };
            var caption = RowLabel(style.Name);
            caption.Margin = new Padding(2, 3, 14, 3);
            legend.Controls.Add(chip);
            legend.Controls.Add(caption);
        }

        var inspection = CreateRow();
        inspection.Controls.AddRange(new Control[] { RowLabel("Позиція"), position, toggle, selected });

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(19), ColumnCount = 1, RowCount = 6
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(toolbar, 0, 1);
        layout.Controls.Add(legend, 0, 2);
        layout.Controls.Add(canvas, 0, 3);
        layout.Controls.Add(totals, 0, 4);
        layout.Controls.Add(inspection, 0, 5);
        Controls.Add(layout);

        generate.Click += (_, _) => GenerateGarland();
        canvas.BulbClicked += index => position.Value = index + 1;
        position.ValueChanged += (_, _) => UpdateSelection();
        toggle.Click += (_, _) =>
        {
            placements[(int)position.Value - 1].Toggle();
            UpdateSelection();
        };
        GenerateGarland();
    }

    private void GenerateGarland()
    {
        var arrangement = order.SelectedIndex == 0 ? GarlandOrder.Repeating : GarlandOrder.Random;
        placements = generator.Generate((int)length.Value, arrangement);
        canvas.SetPlacements(placements);
        position.Value = 1;
        position.Maximum = placements.Count;
        int usedStyles = placements.Select(bulb => bulb.Style).Distinct().Count();
        totals.Text = $"Позицій: {placements.Count}     Спільних об’єктів у гірлянді: {usedStyles}     Типів у фабриці: {factory.Styles.Count}";
        UpdateSelection();
    }

    private void UpdateSelection()
    {
        int index = (int)position.Value - 1;
        var bulb = placements[index];
        int sharing = placements.Count(other => ReferenceEquals(other.Style, bulb.Style));
        toggle.Text = bulb.IsOn ? "Вимкнути" : "Увімкнути";
        selected.Text = $"{bulb.Style.Name} · {(bulb.IsOn ? "світиться" : "вимкнена")} · цей об’єкт використовують {sharing} поз.";
        canvas.SelectBulb(index);
    }

    private static Label RowLabel(string text) => new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left };

    private static FlowLayoutPanel CreateRow() => new()
    {
        Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Margin = new Padding(0, 4, 0, 4)
    };
}
