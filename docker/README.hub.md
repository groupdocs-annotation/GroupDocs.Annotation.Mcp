# GroupDocs.Annotation MCP Server

**[Product page](https://products.groupdocs.com/annotation/mcp/)** · [Documentation](https://docs.groupdocs.com/annotation/mcp/) · [Source](https://github.com/groupdocs-annotation/GroupDocs.Annotation.Mcp)

MCP server that exposes [GroupDocs.Annotation](https://products.groupdocs.com/annotation) as AI-callable tools for Claude, Cursor, GitHub Copilot, and other MCP agents.

## Quick start

```bash
docker run --rm -i \
  -v $(pwd)/documents:/data \
  groupdocs/annotation-net-mcp:latest
```

## Use with Claude Desktop

```json
{
  "mcpServers": {
    "groupdocs-annotation": {
      "command": "docker",
      "args": ["run", "--rm", "-i", "-v", "/path/to/documents:/data", "groupdocs/annotation-net-mcp:latest"]
    }
  }
}
```

## Tools

- **AddAnnotation** — Add a textfield / area / point / arrow / highlight / underline / strikeout annotation; saves the annotated file as `<name>_annotated.<ext>`
- **GetAnnotations** — List all annotations in a document as JSON (id, type, message, page, box, user, replies)
- **UpdateAnnotation** — Modify an existing annotation's message and/or bounding box by id
- **RemoveAnnotations** — Remove annotations by id list, or all if none specified
- **AddReply** — Add a reply / comment thread to an existing annotation
- **RemoveReplies** — Remove replies by reply-id list, by user name, or all
- **ImportAnnotations** — Import annotations from an XML file or another annotated document into a target file
- **ExportAnnotations** — Extract annotations from a document and save them as XML (re-importable via ImportAnnotations)
- **GetDocumentInfo** — Return file type, page count, size, and per-page dimensions as JSON (no modification)
- **GeneratePagesPreview** — Render up to 5 document pages as inline PNG images so AI clients display them directly

## Tags & environment

- Tags: `latest` + an immutable version tag per release matching NuGet (e.g. `26.12.1`).
  Platforms: `linux/amd64`, `linux/arm64`. Also on GHCR: `ghcr.io/groupdocs-annotation/annotation-net-mcp`.
- `GROUPDOCS_MCP_STORAGE_PATH` (default `/data`), `GROUPDOCS_MCP_OUTPUT_PATH` (optional),
  `GROUPDOCS_LICENSE_PATH` — mount your license and point at it to leave evaluation mode
  (see the Licensing section in the GitHub README for the exact evaluation limits).

Full docs, one-click installs for other clients, and licensing details:
**https://github.com/groupdocs-annotation/GroupDocs.Annotation.Mcp**
