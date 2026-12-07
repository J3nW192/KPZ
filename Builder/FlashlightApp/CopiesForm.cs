using FlashlightBuilder;

namespace FlashlightApp;

internal sealed class CopiesForm : Form
{
    private readonly IReadOnlyList<Flashlight> prototypes;
    private readonly List<FlashlightCopy> copies;

    private readonly ComboBox prototypePicker = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, Width = 205, AccessibleName = "Прототип"
    };

    private readonly NumericUpDown quantity = new()
    {
        Minimum = 1, Maximum = 1000, Value = 1, Width = 75, AccessibleName = "Кількість копій за раз"
    };

    private readonly ListBox copyList = new()
    {
        Dock = DockStyle.Fill, IntegralHeight = false, AccessibleName = "Створені копії"
    };

    private readonly TextBox details = new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
        ScrollBars = ScrollBars.Vertical, AccessibleName = "Характеристики ліхтаря"
    };

    private readonly Label summary = new() { AutoSize = true, Padding = new Padding(0, 6, 0, 4) };

    public CopiesForm(IReadOnlyList<Flashlight> prototypes, List<FlashlightCopy> copies)
    {
        this.prototypes = prototypes;
        this.copies = copies;

        Text = "Копії ліхтарів";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(820, 370);
        MinimumSize = new Size(760, 340);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        var clone = new Button { Text = "Створити копії", AutoSize = true, Enabled = false };
        toolbar.Controls.AddRange(new Control[]
        {
            new Label { Text = "Прототип", AutoSize = true, Anchor = AnchorStyles.Left },
            prototypePicker,
            new Label { Text = "Кількість", AutoSize = true, Anchor = AnchorStyles.Left },
            quantity,
            clone
        });

        var copyGroup = new GroupBox { Text = "Створені копії", Dock = DockStyle.Fill };
        copyGroup.Controls.Add(copyList);
        var detailsGroup = new GroupBox { Text = "Характеристики", Dock = DockStyle.Fill };
        detailsGroup.Controls.Add(details);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(toolbar, 0, 0);
        layout.SetColumnSpan(toolbar, 2);
        layout.Controls.Add(copyGroup, 0, 1);
        layout.Controls.Add(detailsGroup, 1, 1);
        layout.Controls.Add(summary, 0, 2);
        layout.SetColumnSpan(summary, 2);
        Controls.Add(layout);

        for (int index = 0; index < prototypes.Count; index++)
            prototypePicker.Items.Add($"№{index + 1} · {prototypes[index].Name}");

        copyList.Items.AddRange(copies.ToArray());
        prototypePicker.SelectedIndexChanged += (_, _) =>
        {
            int selectedIndex = prototypePicker.SelectedIndex;
            clone.Enabled = selectedIndex >= 0;
            copyList.ClearSelected();
            if (selectedIndex >= 0)
                ShowDetails($"Прототип №{selectedIndex + 1}", prototypes[selectedIndex]);
        };
        copyList.SelectedIndexChanged += (_, _) =>
        {
            if (copyList.SelectedItem is FlashlightCopy copy)
                ShowDetails($"Копія №{copy.Number} · прототип №{copy.PrototypeNumber}", copy.Item);
        };
        clone.Click += (_, _) => CreateCopies();
        AcceptButton = clone;
        if (prototypes.Count > 0)
            prototypePicker.SelectedIndex = prototypes.Count - 1;
        UpdateSummary();
    }

    private void CreateCopies()
    {
        int prototypeIndex = prototypePicker.SelectedIndex;
        if (prototypeIndex < 0)
            return;

        IPrototype<Flashlight> prototype = prototypes[prototypeIndex];
        int count = (int)quantity.Value;
        var batch = new FlashlightCopy[count];
        for (int index = 0; index < count; index++)
            batch[index] = new FlashlightCopy(copies.Count + index + 1, prototypeIndex + 1, prototype.Clone());

        copies.AddRange(batch);
        copyList.Items.AddRange(batch);
        copyList.SelectedIndex = copyList.Items.Count - 1;
        UpdateSummary();
    }

    private void ShowDetails(string heading, Flashlight item)
    {
        details.Lines =
        [
            heading, item.Name, "",
            $"Корпус: {item.Body}",
            $"Світло: {item.Light}",
            $"Живлення: {item.Power}",
            $"Керування: {item.Switch}"
        ];
    }

    private void UpdateSummary() => summary.Text = $"Створено копій за сеанс: {copies.Count:N0}";
}
