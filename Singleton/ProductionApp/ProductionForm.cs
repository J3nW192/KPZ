using ProductionServices;

namespace ProductionApp;

internal abstract class ProductionForm : Form
{
    internal DbManager Database { get; } = DbManager.Instance;
    internal DocumentSaver Documents { get; } = DocumentSaver.Instance;
    internal Logger Log { get; } = Logger.Instance;

    protected ProductionForm(string title)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.White;
        Shown += (_, _) => Record("Відкрито форму.");
        FormClosed += (_, _) => Record($"Закрито форму. Результат: {DialogResult}.");
    }

    protected void Record(string action) => Log.Write(Text, action);

    protected void RunAction(string action, Action operation)
    {
        try
        {
            Record(action);
            operation();
        }
        catch (Exception error)
        {
            try
            {
                Record($"Помилка: {error.Message}");
            }
            catch (Exception logError) when (logError is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, logError.Message, "Не вдалося записати журнал",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show(this, error.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected Button ActionButton(string text, string action, Action operation)
    {
        var button = new Button { Text = text, AutoSize = true, Padding = new Padding(7, 2, 7, 2) };
        button.Click += (_, _) => RunAction(action, operation);
        return button;
    }
}
