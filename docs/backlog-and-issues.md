# Backlog & Known Issues

Running list of ideas, planned work, and known limitations for the
GroupDocs.Annotation MCP server. Grouped by topic. Terse on purpose — each line is
a ticket, not an essay. `[ ]` = open, `[x]` = shipped (kept for context).

**Current surface (26.12.2):** `add_annotation`, `get_annotations`, `update_annotation`,
`remove_annotations`, `add_reply`, `remove_replies`, `export_annotations`, `import_annotations`,
`generate_pages_preview`, `get_document_info`.

---

## Confirmed defects — external audit, 2026-08-16

Source: black-box test round against `ghcr.io/groupdocs-annotation/annotation-net-mcp:latest`
(26.7.4, licensed), 46 family-wide defects reported and all 46 independently reproduced with
control calls. A later validation round found **zero false positives**.

`S#` = shared core (`GroupDocs.Mcp.Core`) · `M#` = this repo · `P#` = GroupDocs.Annotation library

**Verdict: authoring and reading work well, but anything that edits an existing annotation fails,
and preview is dead in the Linux image — so 4 of the 10 tools are unusable.** Editing works since
26.12.2 (M1).

### Shared core — fixed once in `GroupDocs.Mcp.Core`, lands here on the next bump

- [ ] **S1** Passing `fileName` crashes any tool — **High**. Unhandled `ArgumentException` in
      `FileResolver.ResolveAsync`; client sees only `An error occurred invoking '<tool>'`.
- [ ] **S2** Missing files return an opaque error — **High**. The `Available files:` listing the
      descriptions promise stays in stderr; also capped at 20 entries.
- [ ] **S3** `isError` is set on crashes but not on real failures — **Med**.

Nothing to do in this repo for S1–S3 beyond re-testing after the Core bump.

### MCP wrapper — this repo

- [x] **M1** Editing any file in the output folder fails — **High**. Fixed in 26.12.2 (changelog 011),
      for `import_annotations` and `remove_replies` too.
      `remove_annotations`, `update_annotation` and `add_reply` all fail on files that
      `add_annotation` itself produced. The server still holds its own read stream when it saves
      back to the same path.
      *Proof:* `remove_annotations {"file":{"filePath":"output/03_pages_text_annotated.pdf"}}` →
      `System.IO.IOException: The process cannot access the file … because it is being used by
      another process.` Reproduced 4× across 3 fresh server processes, including as the very first
      call of a cold process. Control: `add_annotation` writing a **new** output file succeeds.
      Resolver stream still open at `WriteFileAsync(resolved.FileName, rewrite:true)`
      (`RemoveAnnotationsTool.cs:31-67` and twins).
      *Impact:* the natural workflow — annotate, list, then reply/edit/remove — is impossible.
      *Fix:* read the input fully into memory (or close the resolver stream) before saving, or
      save to a temp file and swap.
      **P1 — one change unblocks 3 tools and the whole edit workflow.**
- [ ] **M2** `generate_pages_preview` never works on Linux — **High**. 100% dead:
      `System.Drawing.Common is not supported on non-Windows platforms`.
      *Fix:* if the library's preview API can run without `System.Drawing`, add the native
      dependency to the image; if it is Windows-only, **don't register the tool in Linux images**.
      Needs a word from the library team on which it is. Then add a per-tool smoke test to image CI
      so this class cannot ship again. **P1**
      *Update 26.12.2:* with engine 26.12.0 previews work for DOCX, XLSX and pictures; PDF and PPTX
      still fail. See also P4.
- [ ] **M5** `get_document_info` never returns per-page sizes — **Info**. Other products in the
      family return per-page width/height. **P2**

### Product library — upstream

The `System.Drawing` dependency behind M2. Found with engine 26.12.0 while fixing M1:

- [ ] **P1** Removed annotations and replies can still be read in the file — **High**. The engine keeps
      a history of all versions in the document properties or settings.
- [ ] **P2** In PDF files, a removed highlight, underline or strikeout stays visible on the page — **Med**.
- [ ] **P3** Word documents are saved without their password — **High**. The editing tools refuse to save
      them; the copy that `add_annotation` makes has no password.
- [ ] **P4** On Linux, PPTX files, pictures and Word documents with a point annotation cannot be changed
      ("Unable to load shared library 'gdiplus.dll'") — **High**. The engine's .NET 10 build uses
      System.Drawing.Common 9 for them, which works only on Windows. Same cause as M2.

---

## Known issues & limitations

- **Best validation error in the family** — `Annotation id 1 not found … Call get_annotations to
  see valid IDs: 6.` Keep that bar for new tools.
- `export_annotations` → `import_annotations` via XML round-trips correctly into a clean document.
- Password handling: correct password accepted; missing password gives a clear
  `PasswordProtectedFileException` message.
- The engine (`Annotation.Net80` 26.6.0) depends on `Aspose.Drawing` and does **not** pull
  `System.Drawing.Common` — so the Comparison Linux issue does not apply here. The preview path is
  a separate, narrower problem (M2).
- A `GdiPlusResolver` was tried for this class of issue and **made things worse** (registered on
  the wrong assembly *and* collided with System.Drawing's own resolver); reverted in 26.7.2.
  **Do not retry that approach** — changelog 004 documents it.
- Linux integration leg: `IOException: The server shut down unexpectedly`. Root cause still
  unknown — needs the server's stderr captured in CI.

---

## Tools & functionality

- [x] **M1** fix the self-held file lock (26.12.2).
- [ ] **M2**, **P4** decide what to do about System.Drawing on Linux. **P1**
- [ ] **M5** per-page sizes in `get_document_info`. **P2**
- [ ] `delete_replies` / bulk annotation operations once M1 unblocks the edit path. **P2**

## Testing & CI

- [x] Regression test for M1: annotate → then remove/update/reply **on the produced file**
      (`InPlaceEditTests`, 26.12.2). The other tests mock the storage, which is why this shipped.
- [ ] Add the two mandatory probes: the **`fileName`-only form**, and a **missing file** asserting
      the promised `Available files:` text. Today's oracle passes on the exact defect. **P1**
- [ ] Add a `channel: [dnx, docker]` axis — the current matrix is dnx-only, which is exactly why
      M2 (a Linux-image defect) is invisible to CI while the Windows preview test passes. **P1**
- [ ] Per-tool Linux smoke test in image CI. **P1**
- [ ] Capture the server's stderr in the Linux leg to root-cause the unexpected shutdown. **P1**
- [x] `remove_replies` was untestable during the audit (blocked by M1). Covered by `InPlaceEditTests`.
- [ ] Fix the copy-pasted how-to in the Tests repo: it describes Sign/Verify classes from the
      Signature repo that do not exist here. **P2**

## Documentation & discoverability

- [ ] Document the preview limitation (or removal) per platform once M2 is decided. **P1**
- [ ] Licensing section covering the metered option once it ships. **P1**
- [ ] Refresh the MCP Registry description if the tool set changes with M2.

## Platform & infra (longer-term)

- [ ] Metered licensing (`GROUPDOCS_METERED_PUBLIC_KEY` / `_PRIVATE_KEY`) via
      `GroupDocs.Mcp.Core`, plus the `get_license_status` tool. **P1**
- [ ] HTTP/SSE transport for shared/team deploys (stdio stays default). **P2**
- [ ] Remote storage (URL / S3) via `GroupDocs.Mcp.Core`. **P2**

---

*Evidence: `TEMP_ThirdPartyAnalysis/annotation.md` (per-product findings),
`ALL-PRODUCTS-REPORT.md` (10-product sweep), `VALIDATION-REPORT.md` (why the green suites miss
these). Conventions: any behaviour change ships with a `changelog/NNN-*.md` entry and a CalVer
bump. Integration tests target the published NuGet via `dnx`, so new-tool tests only pass once the
matching version is live.*
