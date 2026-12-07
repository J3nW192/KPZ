namespace BookAccess;

public sealed class BookProxy : IBook
{
    private readonly Lazy<TextBook> book;
    private readonly Dictionary<int, BookPage> pages = new();
    private readonly object sync = new();
    private int cacheHits;

    public BookProxy(string path, int charactersPerPage = 1400)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(charactersPerPage);
        string fullPath = Path.GetFullPath(path);
        book = new Lazy<TextBook>(() => new TextBook(fullPath, charactersPerPage));
    }

    public bool IsLoaded => book.IsValueCreated;
    public int PageCount => book.Value.PageCount;

    public (int CachedPages, int CacheHits) CacheStatus
    {
        get
        {
            lock (sync)
                return (pages.Count, cacheHits);
        }
    }

    public BookPage ReadPage(int pageNumber)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageNumber);
        lock (sync)
        {
            if (pages.TryGetValue(pageNumber, out var cached))
            {
                cacheHits++;
                return cached;
            }

            var page = book.Value.ReadPage(pageNumber);
            pages.Add(pageNumber, page);
            return page;
        }
    }

    public IReadOnlyList<SearchHit> Search(string query)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        return book.Value.Search(query);
    }
}
