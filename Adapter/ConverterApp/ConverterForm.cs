using System.Text;
using FormatAdapters;

namespace ConverterApp;

internal sealed class ConverterForm : Form
{
    private static readonly Color Ink = Color.FromArgb(25, 41, 55);
    private static readonly Color Accent = Color.FromArgb(16, 88, 120);
    private readonly ComboBox direction = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, Width = 140, AccessibleName = "Напрямок перетворення"
    };
    private readonly TextBox input = CreateEditor(readOnly: false);
    private readonly TextBox output = CreateEditor(readOnly: true);
    private readonly GroupBox sourceGroup = new() { Dock = DockStyle.Fill, Padding = new Padding(10) };
    private readonly GroupBox resultGroup = new() { Dock = DockStyle.Fill, Padding = new Padding(10) };
    private readonly Label status = new() { AutoSize = true, Padding = new Padding(0, 7, 0, 0) };
    private readonly Button save = new() { Text = "Зберегти результат", AutoSize = true, Enabled = false };

    public ConverterForm()
    {
        Text = "Адаптер XML ↔ JSON";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1010, 550);
        MinimumSize = new Size(800, 420);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10);
        ForeColor = Ink;
        BackColor = Color.FromArgb(244, 247, 249);

        var title = new Label
        {
            Text = Text, AutoSize = true, Font = new Font(Font.FontFamily, 22, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 10)
        };
        var toolbar = new FlowLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, WrapContents = false, Margin = new Padding(0, 0, 0, 10)
        };
        var example = new Button { Text = "Приклад", AutoSize = true };
        var open = new Button { Text = "Відкрити файл", AutoSize = true };
        var convert = new Button
        {
            Text = "Перетворити", AutoSize = true, FlatStyle = FlatStyle.Flat,
            BackColor = Accent, ForeColor = Color.White
        };
        var reverse = new Button { Text = "Перевірити зворотне", AutoSize = true, Enabled = false };
        direction.Items.AddRange(new object[] { "XML → JSON", "JSON → XML" });
        toolbar.Controls.AddRange(new Control[] { direction, example, open, convert, reverse, save });
        sourceGroup.Controls.Add(input);
        resultGroup.Controls.Add(output);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(title, 0, 0);
        layout.SetColumnSpan(title, 2);
        layout.Controls.Add(toolbar, 0, 1);
        layout.SetColumnSpan(toolbar, 2);
        layout.Controls.Add(sourceGroup, 0, 2);
        layout.Controls.Add(resultGroup, 1, 2);
        layout.Controls.Add(status, 0, 3);
        layout.SetColumnSpan(status, 2);
        Controls.Add(layout);

        direction.SelectedIndexChanged += (_, _) => ResetResult();
        input.TextChanged += (_, _) => ResetResult();
        output.TextChanged += (_, _) => reverse.Enabled = output.TextLength > 0;
        example.Click += (_, _) => LoadExample();
        open.Click += (_, _) => Run(OpenInput);
        convert.Click += (_, _) => Run(ConvertInput);
        save.Click += (_, _) => Run(SaveResult);
        reverse.Click += (_, _) =>
        {
            string result = output.Text;
            direction.SelectedIndex = 1 - direction.SelectedIndex;
            input.Text = result;
            Run(ConvertInput);
        };

        direction.SelectedIndex = 0;
        LoadExample();
    }

    private bool IsXmlInput => direction.SelectedIndex == 0;
    private string SourceFormat => IsXmlInput ? "XML" : "JSON";
    private string ResultFormat => IsXmlInput ? "JSON" : "XML";

    private void ResetResult()
    {
        sourceGroup.Text = $"Вхідні дані · {SourceFormat}";
        resultGroup.Text = $"Результат · {ResultFormat}";
        output.Clear();
        save.Enabled = false;
        SetStatus("Готово до перетворення.");
    }

    private void ConvertInput()
    {
        if (string.IsNullOrWhiteSpace(input.Text))
            throw new FormatException("Вставте дані або відкрийте файл.");

        ITextConverter adapter = IsXmlInput ? new XmlToJsonAdapter() : new JsonToXmlAdapter();
        output.Text = adapter.Convert(input.Text);
        save.Enabled = true;
        SetStatus($"Перетворено {SourceFormat} → {ResultFormat}.");
    }

    private void LoadExample()
    {
        input.Text = IsXmlInput
            ? """
                <?xml version="1.0" encoding="utf-8"?>
                <catalog>
                  <flashlight id="1">
                    <name>Туристичний</name>
                    <power unit="лм">450</power>
                  </flashlight>
                  <flashlight id="2">
                    <name>Кишеньковий</name>
                    <power unit="лм">120</power>
                  </flashlight>
                </catalog>
                """
            : """
                {
                  "name": "Туристичний",
                  "lumens": 450,
                  "modes": ["низький", "високий"],
                  "rechargeable": true,
                  "note": null
                }
                """;
        ResetResult();
    }

    private void OpenInput()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "XML і JSON (*.xml;*.json)|*.xml;*.json|Усі файли (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        string text = File.ReadAllText(dialog.FileName, new UTF8Encoding(false, true));
        direction.SelectedIndex = Path.GetExtension(dialog.FileName).ToLowerInvariant() switch
        {
            ".xml" => 0,
            ".json" => 1,
            _ => direction.SelectedIndex
        };
        input.Text = text;
        ResetResult();
        SetStatus($"Відкрито {Path.GetFileName(dialog.FileName)}.");
    }

    private void SaveResult()
    {
        string extension = ResultFormat.ToLowerInvariant();
        using var dialog = new SaveFileDialog
        {
            Filter = $"{ResultFormat} (*.{extension})|*.{extension}",
            DefaultExt = extension, AddExtension = true, FileName = $"result.{extension}"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        File.WriteAllText(dialog.FileName, output.Text, new UTF8Encoding(false));
        SetStatus($"Збережено {Path.GetFileName(dialog.FileName)}.");
    }

    private void Run(Action operation)
    {
        try
        {
            operation();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or
            System.Xml.XmlException or System.Text.Json.JsonException or ArgumentException or
            FormatException or InvalidOperationException or KeyNotFoundException)
        {
            SetStatus($"Помилка. {error.Message}", isError: true);
        }
    }

    private void SetStatus(string message, bool isError = false)
    {
        status.Text = message;
        status.ForeColor = isError ? Color.Firebrick : Ink;
    }

    private static TextBox CreateEditor(bool readOnly) => new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = readOnly, WordWrap = false,
        ScrollBars = ScrollBars.Both, Font = new Font("Consolas", 10),
        AccessibleName = readOnly ? "Результат" : "Вхідні дані"
    };
}
