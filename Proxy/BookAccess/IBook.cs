namespace BookAccess;

public interface IBook
{
    int PageCount { get; }
    BookPage ReadPage(int pageNumber);
    IReadOnlyList<SearchHit> Search(string query);
}

public sealed record BookPage(int Number, string Text);

public sealed record SearchHit(int PageNumber, int EndPageNumber, int Offset, int HighlightLength, string Preview);
