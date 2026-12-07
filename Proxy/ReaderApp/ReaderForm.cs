using BookAccess;

namespace ReaderApp;

internal sealed class ReaderForm : Form
{
    private static readonly Color Ink = Color.FromArgb(26, 43, 57);
    private static readonly Color Accent = Color.FromArgb(29, 99, 101);

    private readonly Label fileName = new() { AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold) };
    private readonly Label proxyStatus = new() { AutoSize = true, ForeColor = Accent };
    private readonly Label message = new() { AutoSize = true, Padding = new Padding(3, 4, 0, 0) };
    private readonly RichTextBox page = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, DetectUrls = false, BorderStyle = BorderStyle.None,
        BackColor = Color.White, ForeColor = Ink, Font = new Font("Segoe UI", 12),
        AccessibleName = "Текст сторінки"
    };
    private readonly Label pageInfo = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Button previous = new() { Text = "Назад", AutoSize = true };
    private readonly Button next = new() { Text = "Далі", AutoSize = true };
    private readonly NumericUpDown pageNumber = new()
    {
        Minimum = 1, Maximum = 1, Width = 70, AccessibleName = "Номер сторінки"
    };
    private readonly TextBox query = new()
    {
        Dock = DockStyle.Fill, PlaceholderText = "Слово або фраза", MaxLength = 200,
        AccessibleName = "Пошуковий запит"
    };
    private readonly ListView results = new()
    {
        Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false,
        VirtualMode = true, HeaderStyle = ColumnHeaderStyle.Nonclickable, AccessibleName = "Збіги пошуку"
    };

    private BookProxy proxy = null!;
    private IBook Book => proxy;
    private IReadOnlyList<SearchHit> hits = Array.Empty<SearchHit>();
    private int currentPage;

    public ReaderForm()
    {
        Text = "Читач електронних книг";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1070, 620);
        MinimumSize = new Size(880, 470);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 247);
        ForeColor = Ink;

        var header = Row();
        header.Controls.AddRange(new Control[]
        {
            Button("Відкрити TXT", ChooseBook),
            Button("Демонстраційна книга", OpenDemo)
        });

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 5
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(fileName, 0, 1);
        layout.Controls.Add(proxyStatus, 0, 2);
        layout.Controls.Add(CreateReaderWorkspace(), 0, 3);
        layout.Controls.Add(message, 0, 4);
        Controls.Add(layout);

        previous.Click += (_, _) => Run(() => ShowPage(currentPage - 1));
        next.Click += (_, _) => Run(() => ShowPage(currentPage + 1));
        query.KeyDown += (_, args) =>
        {
            if (args.KeyCode == Keys.Enter)
            {
                args.SuppressKeyPress = true;
                Run(Search);
            }
        };

        results.Columns.Add("Стор.", 64);
        var fragment = results.Columns.Add("Фрагмент", 245);
        results.SizeChanged += (_, _) =>
            fragment.Width = Math.Max(100, results.ClientSize.Width - results.Columns[0].Width - SystemInformation.VerticalScrollBarWidth);
        results.RetrieveVirtualItem += (_, args) =>
        {
            if (args.ItemIndex >= hits.Count)
            {
                args.Item = new ListViewItem("");
                return;
            }

            var hit = hits[args.ItemIndex];
            string span = hit.PageNumber == hit.EndPageNumber
                ? hit.PageNumber.ToString()
                : $"{hit.PageNumber}–{hit.EndPageNumber}";
            args.Item = new ListViewItem(new[] { span, hit.Preview });
        };
        results.ItemActivate += (_, _) => Run(ShowSelectedHit);
        OpenDemo();
    }

    private Control CreateReaderWorkspace()
    {
        var reader = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.White };
        reader.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        reader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var readingArea = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
        readingArea.Controls.Add(page);
        var pager = Row();
        pager.Padding = new Padding(11, 2, 4, 5);
        pager.Controls.AddRange(new Control[]
        {
            previous, next, pageNumber, Button("До сторінки", () => ShowPage((int)pageNumber.Value)), pageInfo
        });
        reader.Controls.Add(readingArea, 0, 0);
        reader.Controls.Add(pager, 0, 1);

        var find = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        find.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        find.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        find.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        find.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        find.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        find.Controls.Add(query, 0, 0);
        find.Controls.Add(Button("Шукати", Search), 1, 0);
        find.Controls.Add(results, 0, 1);
        find.SetColumnSpan(results, 2);
        var jump = Button("Перейти до збігу", ShowSelectedHit);
        jump.Enabled = false;
        results.SelectedIndexChanged += (_, _) => jump.Enabled = results.SelectedIndices.Count > 0;
        find.Controls.Add(jump, 0, 2);

        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 10, 0, 0)
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        workspace.Controls.Add(reader, 0, 0);
        workspace.Controls.Add(find, 1, 0);
        return workspace;
    }

    private void OpenDemo() => AttachBook(Path.Combine(AppContext.BaseDirectory, "DemoBook.txt"), "Маяк біля затоки");

    private void ChooseBook()
    {
        using var dialog = new OpenFileDialog { Filter = "Текстові книги (*.txt)|*.txt" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            AttachBook(dialog.FileName, Path.GetFileNameWithoutExtension(dialog.FileName));
    }

    private void AttachBook(string path, string title)
    {
        proxy = new BookProxy(path);
        fileName.Text = title;
        currentPage = 0;
        page.Clear();
        pageNumber.Maximum = 1;
        pageNumber.Value = 1;
        previous.Enabled = false;
        next.Enabled = false;
        pageInfo.Text = "Книгу вибрано";
        query.Clear();
        SetHits(Array.Empty<SearchHit>());
        SetMessage("Перейдіть до першої сторінки або запустіть пошук.");
        UpdateProxyStatus();
    }

    private void ShowPage(int number, SearchHit? hit = null)
    {
        var bookPage = Book.ReadPage(number);
        int count = Book.PageCount;
        currentPage = number;
        page.Text = bookPage.Text;
        pageNumber.Maximum = count;
        pageNumber.Value = number;
        previous.Enabled = number > 1;
        next.Enabled = number < count;
        pageInfo.Text = $"Сторінка {number} з {count}";
        if (hit is null)
        {
            page.Select(0, 0);
            page.ScrollToCaret();
            SetMessage(bookPage.Text.Length == 0 ? "Книга порожня." : "");
        }
        else
        {
            page.Select(hit.Offset, hit.HighlightLength);
            page.SelectionBackColor = Color.FromArgb(255, 226, 142);
            page.ScrollToCaret();
            page.Select(hit.Offset, 0);
            string location = hit.PageNumber == hit.EndPageNumber
                ? $"сторінка {hit.PageNumber}"
                : $"сторінки {hit.PageNumber}–{hit.EndPageNumber}";
            SetMessage($"Збіг: {location}.");
        }
    }

    private void Search()
    {
        SetHits(Array.Empty<SearchHit>());
        if (string.IsNullOrWhiteSpace(query.Text))
        {
            SetMessage("Введіть слово або фразу.");
            query.Focus();
            return;
        }

        SetHits(Book.Search(query.Text));
        SetMessage(hits.Count == 0 ? "Збігів немає." : $"Знайдено збігів: {hits.Count}. Виберіть результат, щоб перейти до тексту.");
    }

    private void SetHits(IReadOnlyList<SearchHit> updated)
    {
        results.SelectedIndices.Clear();
        hits = updated;
        results.VirtualListSize = hits.Count;
        results.Invalidate();
    }

    private void ShowSelectedHit()
    {
        if (results.SelectedIndices.Count == 0)
            return;

        var hit = hits[results.SelectedIndices[0]];
        ShowPage(hit.PageNumber, hit);
    }

    private void UpdateProxyStatus()
    {
        var (cached, reused) = proxy.CacheStatus;
        proxyStatus.Text = proxy.IsLoaded
            ? $"Проксі · сторінок у кеші: {cached} · звернень до кешу: {reused}"
            : "Проксі · файл ще не прочитано";
    }

    private void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or
            System.Text.RegularExpressions.RegexMatchTimeoutException)
        {
            SetMessage($"Помилка. {error.Message}", isError: true);
        }
        finally
        {
            UpdateProxyStatus();
        }
    }

    private void SetMessage(string text, bool isError = false)
    {
        message.Text = text;
        message.ForeColor = isError ? Color.Firebrick : Ink;
    }

    private Button Button(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += (_, _) => Run(action);
        return button;
    }

    private static FlowLayoutPanel Row() => new()
    {
        AutoSize = true, Dock = DockStyle.Fill, WrapContents = false
    };
}
