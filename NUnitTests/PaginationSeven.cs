namespace NUnitTests;

public static class PaginationSeven
{
    private static string Ellipsis => "...";

    public static string Pagination(int currentPage, int pagesCount)
    {
        if (DoesNotRequireEllipsis(pagesCount)) return PaginationWithoutEllipsis(currentPage, pagesCount);

        if (AtBeginning(currentPage)) return PaginationAtBeginningWithEllipsis(currentPage, pagesCount);

        if (AtEnd(currentPage, pagesCount)) return PaginationAtEndWithEllipsis(currentPage, pagesCount);

        return PaginationWithEllipsis(currentPage, pagesCount);
    }

    private static string PaginationWithEllipsis(int currentPage, int pagesCount)
    {
        return $"1 {Ellipsis} {currentPage - 1} ({currentPage}) {currentPage + 1} {Ellipsis} {pagesCount}";
    }

    private static string PaginationAtEndWithEllipsis(int currentPage, int pagesCount)
    {
        var parts = new List<string>
        {
            "1",
            Ellipsis
        };
        parts.AddRange(ToOutputs(currentPage, pagesCount - 4, pagesCount));

        return string.Join(" ", parts);
    }

    private static string PaginationAtBeginningWithEllipsis(int currentPage, int pagesCount)
    {
        var parts = new List<string>();
        parts.AddRange(ToOutputs(currentPage, 1, 4));
        parts.Add("5");
        parts.Add(Ellipsis);
        parts.Add(pagesCount.ToString());

        return string.Join(" ", parts);
    }

    private static string PaginationWithoutEllipsis(int currentPage, int pagesCount)
    {
        var parts = ToOutputs(currentPage, 1, pagesCount);

        return string.Join(" ", parts);
    }

    private static bool DoesNotRequireEllipsis(int pagesCount)
    {
        return pagesCount <= 7;
    }

    private static bool AtEnd(int currentPage, int pagesCount)
    {
        return currentPage >= pagesCount - 3;
    }

    private static bool AtBeginning(int currentPage)
    {
        return currentPage <= 4;
    }

    private static List<string> ToOutputs(int currentPage, int begin, int end)
    {
        var outputs = new List<string>();

        for (var page = begin; page <= end; page++)
            outputs.Add(ToOutput(currentPage, page));

        return outputs;
    }

    private static string ToOutput(int currentPage, int page)
    {
        return page == currentPage ? ToCurrentPageOutput(page) : ToOtherPageOutput(page);
    }

    private static string ToCurrentPageOutput(int page)
    {
        return $"({page})";
    }

    private static string ToOtherPageOutput(int page)
    {
        return page.ToString();
    }
}