using ProductionServices;

namespace ProductionApp;

internal sealed class EntryForm : ProductionForm
{
    private readonly DateTimePicker date = new()
    {
        Format = DateTimePickerFormat.Short, Dock = DockStyle.Fill, AccessibleName = "Дата випуску"
    };

    private readonly TextBox product = new() { MaxLength = 120, Dock = DockStyle.Fill, AccessibleName = "Продукція" };
    private readonly NumericUpDown quantity = new()
    {
        Minimum = 1, Maximum = 1_000_000_000, Dock = DockStyle.Fill, AccessibleName = "Кількість"
    };

    public EntryForm(ProductionEntry? entry) : base(entry is null ? "Новий запис" : "Редагування запису")
    {
        ClientSize = new Size(400, 170);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;

        if (entry is not null)
        {
            date.Value = entry.Date.ToDateTime(TimeOnly.MinValue);
            product.Text = entry.Product;
            quantity.Value = entry.Quantity;
        }

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int row = 0; row < 4; row++)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(new Label { Text = "Дата випуску", AutoSize = true }, 0, 0);
        layout.Controls.Add(date, 1, 0);
        layout.Controls.Add(new Label { Text = "Продукція", AutoSize = true }, 0, 1);
        layout.Controls.Add(product, 1, 1);
        layout.Controls.Add(new Label { Text = "Кількість, шт.", AutoSize = true }, 0, 2);
        layout.Controls.Add(quantity, 1, 2);

        var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        var save = ActionButton("Зберегти", "Запит збереження запису.", () =>
        {
            if (string.IsNullOrWhiteSpace(product.Text))
            {
                Record("Збереження відхилено: порожня назва продукції.");
                MessageBox.Show(this, "Введіть назву продукції.", Text);
                product.Focus();
                return;
            }

            long id = Database.Save(new ProductionEntry(
                entry?.Id ?? 0, DateOnly.FromDateTime(date.Value), product.Text, (int)quantity.Value));
            Record(entry is null ? $"Створено запис №{id}." : $"Оновлено запис №{id}.");
            DialogResult = DialogResult.OK;
        });
        var cancel = ActionButton("Скасувати", "Редагування скасовано.", () => DialogResult = DialogResult.Cancel);

        buttons.Controls.AddRange(new Control[] { save, cancel });
        layout.Controls.Add(buttons, 1, 3);
        Controls.Add(layout);
        AcceptButton = save;
        CancelButton = cancel;
        date.ValueChanged += (_, _) => Record($"Змінено дату випуску на {date.Value:yyyy-MM-dd}.");
        product.ModifiedChanged += (_, _) =>
        {
            if (product.Modified)
                Record("Змінено назву продукції.");
        };
        product.Leave += (_, _) => product.Modified = false;
        quantity.ValueChanged += (_, _) => Record($"Змінено кількість на {quantity.Value:N0}.");
    }
}
