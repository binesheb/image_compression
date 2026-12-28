# image_compression

Minimal Windows console utility that converts an image to JPEG and reduces JPEG quality until the encoded output is at or below a requested target size when that target is achievable.

## Current status

This is a small source-level prototype, not a packaged production application. The implementation currently uses .NET's `System.Drawing` JPEG encoder and expects a Windows environment with the required runtime support.

## Usage

On Windows with the stable .NET 10 SDK installed (global.json selects the newest installed 10.0 feature band), from the repository root:

```powershell
dotnet build ImageCompression.csproj -c Release
dotnet run --project ImageCompression.csproj -- "C:\images\photo.png"
dotnet run --project tests/SmokeTests.csproj -c Release
```

The smoke test generates and cleans up synthetic files; it does not touch your personal images. The Windows Desktop runtime is used for the existing System.Drawing encoder, without a separate NuGet dependency.

Run the program and either provide an input image path as the first argument or enter it when prompted. Then enter the desired maximum size in KB and the output path.

Example:

```text
image_compression.exe "C:\\images\\photo.png"
Enter the desired file size in KB: 500
Enter the output file path: C:\\images\\photo-compressed.jpg
```

The tool starts at high JPEG quality and progressively lowers quality until the encoded image fits the requested limit or the quality range is exhausted. The source image is not modified. Output is staged beside the destination and published only if its name is still unused; do not select an existing file.

## Exit codes

| Exit | Meaning |
|---:|---|
| 0 | JPEG written and requested maximum met |
| 2 | Invalid input, requested size or output path |
| 3 | JPEG written as best effort but exceeds the requested maximum |
| 4 | Decode, encode or output I/O failure |

Successful and best-effort output report exact bytes; the target uses 1024 bytes per KB. Exit 3 still produces a separate JPEG when possible and never means the requested maximum was met. Existing files are not overwritten.

## Limitations

- Output is always JPEG, regardless of the source format.
- A requested size is a target maximum, not a guarantee: some images cannot be reduced below the requested size using the current encoder and quality range.
- The prototype currently has no packaged installer or GUI.
- JPEG metadata, transparency, and other source-format-specific features may not survive conversion.

## Updating

`main` is the source of truth. Use the documented manual update procedure in [UPDATE.md](UPDATE.md). Automatic self-updating is intentionally not enabled while the project remains an un-packaged source-level prototype.

## License

No explicit license has been declared yet; treat the repository as source-available rather than assuming reuse rights.
