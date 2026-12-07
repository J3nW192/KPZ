using ProductionServices;

namespace ProductionApp;

internal sealed class ReportsForm : ProductionForm
{
    private readonly ListBox reports = new() { Dock = DockStyle.Fill, AccessibleName = "Збережені звіти" };
    private readonly Label status = new() { AutoSize = true, Padding = new Padding(0, 5, 0, 5) };

    public ReportsForm() : base("Звіти про випуск")
    {
        ClientSize = new Size(670, 320);
        MinimumSize = new Size(590, 250);

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        toolbar.Controls.AddRange(new Control[]
        {
            ActionButton("Зберегти звіт CSV", "Запит збереження звіту CSV.", SaveReport),
            ActionButton("Оновити список", "Оновлено список звітів.", RefreshReports),
            ActionButton("Закрити", "Обрано закриття звітів.", Close)
        });

        var path = new TextBox
        {
            Dock = DockStyle.Fill, ReadOnly = true, Text = Documents.RepositoryPath,
            AccessibleName = "Шлях до репозиторію звітів"
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(path, 0, 1);
        layout.Controls.Add(status, 0, 2);
        layout.Controls.Add(reports, 0, 3);
        Controls.Add(layout);

        reports.SelectedIndexChanged += (_, _) =>
        {
            if (reports.SelectedItem is string name)
                Record($"Обрано звіт {name}.");
        };
        Shown += (_, _) => RunAction("Завантажено список звітів.", RefreshReports);
    }

    private void RefreshReports()
    {
        reports.Items.Clear();
        var names = Documents.ListReports().Select(path => Path.GetFileName(path)).ToArray();
        reports.Items.AddRange(names);
        status.Text = $"Збережених звітів: {names.Length}";
    }

    private void SaveReport()
    {
        var entries = Database.ReadAll();
        string path = Documents.SaveReport(entries);
        Record($"Збережено звіт {Path.GetFileName(path)}. Записів: {entries.Count}.");
        RefreshReports();
        status.Text = $"Звіт збережено. Записів у звіті: {entries.Count}.";
    }
}
