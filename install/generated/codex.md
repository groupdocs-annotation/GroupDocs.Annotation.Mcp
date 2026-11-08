# Codex CLI (OpenAI)

```bash
codex mcp add groupdocs-annotation -- dnx GroupDocs.Annotation.Mcp --yes
```

Or add to `~/.codex/config.toml`:

```toml
[mcp_servers.groupdocs-annotation]
command = "dnx"
args = ["GroupDocs.Annotation.Mcp", "--yes"]

[mcp_servers.groupdocs-annotation.env]
GROUPDOCS_MCP_STORAGE_PATH = "/path/to/documents"
GROUPDOCS_MCP_OUTPUT_PATH = "/path/to/documents"
GROUPDOCS_LICENSE_PATH = ""   # empty = evaluation mode; set to your GroupDocs.Total.lic to lift limits
```

Pin a version by replacing `GroupDocs.Annotation.Mcp` with `GroupDocs.Annotation.Mcp@26.11.0`.
