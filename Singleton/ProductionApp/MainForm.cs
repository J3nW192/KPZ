using ProductionServices;

namespace ProductionApp;

internal sealed class MainForm : ProductionForm
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill,
        BackgroundColor = Color.White,
        ReadOnly = true,
        AutoGenerateColumns = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private readonly Label summary = new() { AutoSize = true, Padding = new Padding(0, 6, 0, 6) };

    public MainForm() : base("Облік випуску продукції")
    {
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(780, 480);
        MinimumSize = new Size(670, 360);

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductionEntry.Date), HeaderText = "Дата випуску", FillWeight = 25
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductionEntry.Product), HeaderText = "Продукція", FillWeight = 55
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductionEntry.Quantity), HeaderText = "Кількість, шт.", FillWeight = 20,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0"
            }
        });

        var toolbar = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = false };
        toolbar.Controls.AddRange(new Control[]
        {
            ActionButton("Додати", "Обрано додавання запису.", () => Edit(null)),
            ActionButton("Редагувати", "Обрано редагування запису.", () => WithSelection(Edit)),
            ActionButton("Видалити", "Обрано видалення запису.", () => WithSelection(Delete)),
            ActionButton("Оновити", "Оновлено список записів.", RefreshEntries),
            ActionButton("Звіти", "Обрано перегляд звітів.", () =>
            {
                using var reports = new ReportsForm();
                reports.ShowDialog(this);
            })
        });

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(summary, 0, 1);
        layout.Controls.Add(grid, 0, 2);
        Controls.Add(layout);

        grid.CellClick += (_, args) =>
        {
            if (args.RowIndex >= 0 && grid.Rows[args.RowIndex].DataBoundItem is ProductionEntry entry)
                Record($"Обрано запис №{entry.Id}.");
        };
        grid.CellDoubleClick += (_, args) =>
        {
            if (args.RowIndex >= 0)
                RunAction("Запит редагування з таблиці.", () => WithSelection(Edit));
        };
        Shown += (_, _) => RunAction("Завантажено список записів.", RefreshEntries);
    }

    private void RefreshEntries()
    {
        var entries = Database.ReadAll();
        grid.DataSource = entries.ToList();
        summary.Text = $"Записів: {entries.Count:N0}     Випущено: {entries.Sum(entry => (long)entry.Quantity):N0} шт.";
    }

    private void WithSelection(Action<ProductionEntry> operation)
    {
        if (grid.CurrentRow?.DataBoundItem is ProductionEntry entry)
            operation(entry);
        else
        {
            Record("Дію пропущено: запис не обрано.");
            MessageBox.Show(this, "Оберіть запис у таблиці.", Text);
        }
    }

    private void Edit(ProductionEntry? entry)
    {
        using var editor = new EntryForm(entry);
        if (editor.ShowDialog(this) == DialogResult.OK)
            RefreshEntries();
    }

    private void Delete(ProductionEntry entry)
    {
        Record($"Запит підтвердження видалення запису №{entry.Id}.");
        if (MessageBox.Show(this, $"Видалити запис «{entry.Product}»?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            Record($"Видалення запису №{entry.Id} скасовано.");
            return;
        }

        bool removed = Database.Delete(entry.Id);
        Record(removed ? $"Видалено запис №{entry.Id}." : $"Запис №{entry.Id} уже відсутній.");
        RefreshEntries();
    }
}
