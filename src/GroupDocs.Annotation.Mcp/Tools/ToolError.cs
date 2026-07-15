using System.Text;

namespace GroupDocs.Annotation.Mcp.Tools;

// Shared descriptive-error formatter for the tool surface. Engine failures are
// surfaced as text (not MCP's opaque "An error occurred invoking '<tool>'") so
// AI agents and integration tests can read the cause. The text always starts
// with "<op> failed for '<file>'[<subjectSuffix>]: ..." — integration tests
// match that per-tool prefix (e.g. "Annotation lookup failed for",
// "Reply removal failed for", "Preview generation failed for").
//
// subjectSuffix carries any extra per-tool context that some tools append after
// the file name and before the colon (e.g. " (type: 'highlight')",
// " (id: 7)", " (source: 'notes.xml')"); pass null when a tool has none. Keeping
// the format here byte-identical to the previous per-class FormatException
// helpers preserves the failure prefixes the tests assert on.
internal static class ToolError
{
    public static string Format(string op, string file, Exception ex, string? subjectSuffix = null)
    {
        var sb = new StringBuilder();
        sb.Append($"{op} failed for '{file}'{subjectSuffix}: {ex.GetType().FullName}: {ex.Message}");
        var inner = ex.InnerException;
        for (int depth = 0; inner != null && depth < 5; depth++, inner = inner.InnerException)
            sb.Append($" | inner({depth}): {inner.GetType().FullName}: {inner.Message}");
        return sb.ToString();
    }
}
