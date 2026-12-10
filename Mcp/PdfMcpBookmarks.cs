using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PDF_simple_edit.Services;

namespace PDF_simple_edit.Mcp;

internal static partial class PdfMcpTools
{
    // Outline entries come from the saved file. A bookmark may use a non-page
    // destination (URI, launch, remote GoTo), which keeps page null.
    private static Task<object> ReadBookmarksAsync(PdfMcpArguments a, byte[] bytes, string revision, CancellationToken cancellation) =>
        Task.Run<object>(() =>
        {
            cancellation.ThrowIfCancellationRequested();
            var bookmarks = PdfBookmarkService.Read(bytes);
            using var pdf = Open(bytes);
            cancellation.ThrowIfCancellationRequested();
            return new
            {
                inputPath = a.Path("inputPath"), revision, pageCount = pdf.GetNumberOfPages(),
                bookmarkCount = bookmarks.Sum(bookmark => 1 + CountBookmarks(bookmark.Children)),
                bookmarks = DescribeBookmarks(bookmarks),
                note = "Reads the document outline. Pages are 1-based and null when a bookmark has no page destination."
            };
        }, cancellation);

    private static object[] DescribeBookmarks(IEnumerable<PdfBookmark> bookmarks) => bookmarks.Select(bookmark => (object)new
    {
        title = bookmark.Title,
        page = bookmark.PageIndex + 1,
        depth = bookmark.Depth,
        indexPath = bookmark.IndexPath,
        children = DescribeBookmarks(bookmark.Children)
    }).ToArray();

    private static int CountBookmarks(IEnumerable<PdfBookmark> children) => children.Sum(child => 1 + CountBookmarks(child.Children));
}
