using UserActionLogging;

namespace LoggingDemo;

internal sealed class LoggingForm : Form
{
    private readonly ComboBox destination = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox journal = new()
    {
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        Dock = DockStyle.Fill,
        AccessibleName = "Журнал дій"
    };

    private readonly string logPath = Path.Combine(AppContext.BaseDirectory, "actions.log");

    public LoggingForm()
    {
        Text = "Журнал дій користувача";
        ClientSize = new Size(640, 340);
        MinimumSize = new Size(500, 250);

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 3
        };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var toolbar = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        var destinationLabel = new Label { Text = "Записувати в", AutoSize = true, Anchor = AnchorStyles.Left };
        destination.AccessibleName = destinationLabel.Text;
        destination.Items.AddRange(new object[] { "Файл", "Консоль", "Поле журналу" });
        destination.SelectedIndex = 2;

        var openButton = new Button { Text = "Відкрити форму", AutoSize = true };
        var clearButton = new Button { Text = "Очистити поле", AutoSize = true };
        var status = new Label { AutoSize = true, Text = "Оберіть спосіб запису та виконайте дію." };

        var fileFactory = new FileLoggerFactory(logPath);
        var consoleFactory = new ConsoleLoggerFactory();
        var componentFactory = new ComponentLoggerFactory(entry => journal.AppendText(entry + Environment.NewLine));

        openButton.Click += (_, _) =>
        {
            using var dialog = new Form
            {
                Text = "Додаткова форма",
                ClientSize = new Size(280, 110),
                StartPosition = FormStartPosition.CenterParent
            };
            RecordAction("Відкрито додаткову форму");
            dialog.ShowDialog(this);
        };
        clearButton.Click += (_, _) =>
        {
            journal.Clear();
            RecordAction("Очищено поле журналу");
        };

        toolbar.Controls.AddRange(new Control[] { destinationLabel, destination, openButton, clearButton });
        panel.Controls.Add(toolbar, 0, 0);
        panel.Controls.Add(status, 0, 1);
        panel.Controls.Add(journal, 0, 2);
        Controls.Add(panel);

        void RecordAction(string action)
        {
            LoggerFactory factory = destination.SelectedIndex switch
            {
                0 => fileFactory,
                1 => consoleFactory,
                _ => componentFactory
            };

            try
            {
                factory.LogAction(action);
                status.Text = factory == fileFactory ? $"Записано у файл {logPath}" : $"Записано. {action}.";
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                status.Text = $"Помилка запису. {error.Message}";
            }
        }
    }
}
