using System.Text;
using System.Text.RegularExpressions;

namespace BookAccess;

internal sealed class TextBook : IBook
{
    private const string WordCharacter = @"[\p{L}\p{M}\p{N}_'’ʼ]";

    private readonly string text;
    private readonly int[] pageStarts;

    public TextBook(string path, int charactersPerPage)
    {
        text = File.ReadAllText(path, new UTF8Encoding(false, true)).ReplaceLineEndings("\n");
        pageStarts = Paginate(text, charactersPerPage);
    }

    public int PageCount => pageStarts.Length;

    public BookPage ReadPage(int pageNumber)
    {
        if (pageNumber < 1 || pageNumber > PageCount)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Такої сторінки немає.");

        int index = pageNumber - 1;
        return new BookPage(pageNumber, text[pageStarts[index]..EndOfPage(index)]);
    }

    public IReadOnlyList<SearchHit> Search(string query)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        string[] terms = query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        string pattern = string.Join(@"\s+", terms.Select(Regex.Escape));
        if (IsWordCharacter(terms[0][0]))
            pattern = $"(?<!{WordCharacter})" + pattern;
        if (IsWordCharacter(terms[^1][^1]))
            pattern += $"(?!{WordCharacter})";

        var expression = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
            TimeSpan.FromSeconds(2));
        var hits = new List<SearchHit>();
        foreach (Match match in expression.Matches(text))
        {
            int startPage = LocatePage(match.Index);
            int endPage = LocatePage(match.Index + match.Length - 1);
            int length = Math.Min(match.Length, EndOfPage(startPage) - match.Index);
            hits.Add(new SearchHit(startPage + 1, endPage + 1,
                match.Index - pageStarts[startPage], length, MakePreview(match)));
        }

        return hits.AsReadOnly();
    }

    private static int[] Paginate(string text, int charactersPerPage)
    {
        var starts = new List<int> { 0 };
        int start = 0;
        while (text.Length - start > charactersPerPage)
        {
            int target = start + charactersPerPage;
            int minimum = target - Math.Min(100, charactersPerPage / 3);
            int end = target;
            while (end > minimum && !char.IsWhiteSpace(text[end - 1]))
                end--;

            if (end == minimum && !char.IsWhiteSpace(text[end - 1]))
                end = target;

            if (char.IsHighSurrogate(text[end - 1]) && char.IsLowSurrogate(text[end]))
                end++;

            if (end == text.Length)
                break;
            starts.Add(end);
            start = end;
        }

        return starts.ToArray();
    }

    private int EndOfPage(int index) => index + 1 < PageCount ? pageStarts[index + 1] : text.Length;

    private int LocatePage(int offset)
    {
        int index = Array.BinarySearch(pageStarts, offset);
        return index >= 0 ? index : ~index - 1;
    }

    private string MakePreview(Match match)
    {
        int left = Math.Max(0, match.Index - 12);
        int right = match.Index + match.Length;
        right += Math.Min(48, text.Length - right);
        if (left > 0 && char.IsLowSurrogate(text[left]) && char.IsHighSurrogate(text[left - 1]))
            left--;
        if (right < text.Length && char.IsLowSurrogate(text[right]) && char.IsHighSurrogate(text[right - 1]))
            right++;

        string fragment = string.Join(' ', text[left..right].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return (left > 0 ? "…" : "") + fragment + (right < text.Length ? "…" : "");
    }

    private static bool IsWordCharacter(char value) =>
        char.IsLetterOrDigit(value) || char.GetUnicodeCategory(value) is
            System.Globalization.UnicodeCategory.NonSpacingMark or
            System.Globalization.UnicodeCategory.SpacingCombiningMark or
            System.Globalization.UnicodeCategory.EnclosingMark ||
        value is '_' or '\'' or '’' or 'ʼ';
}
