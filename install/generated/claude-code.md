# Claude Code

```bash
claude mcp add groupdocs-annotation -- dnx GroupDocs.Annotation.Mcp --yes
```

With storage folder and license:

```bash
claude mcp add groupdocs-annotation -e GROUPDOCS_MCP_STORAGE_PATH=/path/to/documents -e GROUPDOCS_LICENSE_PATH=/path/to/GroupDocs.Total.lic -- dnx GroupDocs.Annotation.Mcp --yes
```

Pin a version by replacing `GroupDocs.Annotation.Mcp` with `GroupDocs.Annotation.Mcp@26.11.0`.
