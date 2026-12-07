using FlashlightBuilder;

namespace FlashlightApp;

internal sealed class WorkshopForm : Form
{
    private static readonly Color Ink = Color.FromArgb(24, 38, 52);
    private static readonly Color Muted = Color.FromArgb(77, 94, 110);
    private static readonly Color Accent = Color.FromArgb(15, 98, 79);

    private readonly ComboBox configuration = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, Width = 195, AccessibleName = "Конфігурація"
    };

    private readonly ListBox steps = new()
    {
        Dock = DockStyle.Fill, IntegralHeight = false, SelectionMode = SelectionMode.None,
        BorderStyle = BorderStyle.None, AccessibleName = "Етапи складання"
    };

    private readonly Label[] parts = [new(), new(), new(), new()];
    private readonly Label status = new() { AutoSize = true, ForeColor = Ink, Padding = new Padding(0, 5, 0, 2) };
    private readonly ProgressBar progress = new()
    {
        Dock = DockStyle.Fill, Height = 12, Maximum = AssemblyDirector.StepNames.Count,
        AccessibleName = "Прогрес складання"
    };

    private readonly Button next = new()
    {
        Text = "Наступний крок", AutoSize = true, BackColor = Accent, ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat, Padding = new Padding(10, 4, 10, 4)
    };

    private readonly List<Flashlight> prototypes = [];
    private readonly List<FlashlightCopy> copies = [];
    private AssemblyDirector director = null!;

    public WorkshopForm()
    {
        Text = "Будівельник ліхтарів";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(920, 430);
        MinimumSize = new Size(900, 430);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(243, 246, 247);
        ForeColor = Ink;
        AutoScaleMode = AutoScaleMode.Font;

        var title = new Label
        {
            Text = Text, AutoSize = true, Font = new Font(Font.FontFamily, 21, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 14)
        };
        var controls = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 12)
        };
        controls.Controls.Add(new Label
        {
            Text = "Конфігурація", AutoSize = true, Margin = new Padding(0, 10, 6, 0)
        });
        configuration.Items.AddRange(new object[] { "Кишеньковий", "Туристичний", "Майстерневий" });
        configuration.Margin = new Padding(3, 7, 12, 0);
        var reset = new Button { Text = "Почати спочатку", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
        var copyButton = new Button
        {
            Text = "Копії ліхтарів", AutoSize = true, Enabled = false, Padding = new Padding(8, 3, 8, 3)
        };
        copyButton.Click += (_, _) =>
        {
            using var dialog = new CopiesForm(prototypes, copies);
            dialog.ShowDialog(this);
        };
        controls.Controls.AddRange(new Control[] { configuration, next, reset, copyButton });

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 2, RowCount = 5
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var sequence = new GroupBox { Text = "Етапи складання", Dock = DockStyle.Fill, Padding = new Padding(12) };
        sequence.Controls.Add(steps);
        var components = new GroupBox { Text = "Деталі ліхтаря", Dock = DockStyle.Fill, Padding = new Padding(12) };
        components.Controls.Add(CreatePartsTable());

        layout.Controls.Add(title, 0, 0);
        layout.SetColumnSpan(title, 2);
        layout.Controls.Add(controls, 0, 1);
        layout.SetColumnSpan(controls, 2);
        layout.Controls.Add(sequence, 0, 2);
        layout.Controls.Add(components, 1, 2);
        layout.Controls.Add(status, 0, 3);
        layout.SetColumnSpan(status, 2);
        layout.Controls.Add(progress, 0, 4);
        layout.SetColumnSpan(progress, 2);
        Controls.Add(layout);

        next.Click += (_, _) =>
        {
            if (director.Advance() && director.Result is { } completed)
            {
                prototypes.Add(completed);
                copyButton.Enabled = true;
            }
            RenderAssembly();
        };
        reset.Click += (_, _) => StartAssembly();
        configuration.SelectedIndexChanged += (_, _) => StartAssembly();
        configuration.SelectedIndex = 0;
        AcceptButton = next;
    }

    private TableLayoutPanel CreatePartsTable()
    {
        string[] labels = ["Корпус", "Світло", "Живлення", "Керування"];
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = labels.Length };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (int row = 0; row < labels.Length; row++)
        {
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / labels.Length));
            table.Controls.Add(new Label { Text = labels[row], AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            parts[row].Dock = DockStyle.Fill;
            parts[row].TextAlign = ContentAlignment.MiddleLeft;
            parts[row].AccessibleName = labels[row];
            table.Controls.Add(parts[row], 1, row);
        }

        return table;
    }

    private void StartAssembly()
    {
        IFlashlightBuilder builder = configuration.SelectedIndex switch
        {
            0 => new PocketFlashlightBuilder(),
            1 => new HikingFlashlightBuilder(),
            2 => new WorkshopFlashlightBuilder(),
            _ => throw new InvalidOperationException("Оберіть конфігурацію.")
        };
        director = new AssemblyDirector(builder);
        RenderAssembly();
    }

    private void RenderAssembly()
    {
        var preview = director.Preview;
        string?[] values = [preview.Body, preview.Light, preview.Power, preview.Switch];
        for (int index = 0; index < values.Length; index++)
        {
            parts[index].Text = values[index] ?? "Очікує встановлення";
            parts[index].ForeColor = values[index] is null ? Muted : Accent;
        }

        int completed = director.CompletedSteps;
        steps.BeginUpdate();
        steps.Items.Clear();
        for (int index = 0; index < AssemblyDirector.StepNames.Count; index++)
        {
            string marker = index < completed ? "✓" : index == completed ? "→" : "·";
            steps.Items.Add($"{marker}   {index + 1}. {AssemblyDirector.StepNames[index]}");
        }
        steps.EndUpdate();

        progress.Value = completed;
        next.Enabled = director.Result is null;
        status.Text = director.Result is { } result
            ? $"Готовий ліхтар — {result.Name.ToLowerInvariant()}. Додано до прототипів."
            : $"Виконано кроків: {completed} із {AssemblyDirector.StepNames.Count}";
    }
}
