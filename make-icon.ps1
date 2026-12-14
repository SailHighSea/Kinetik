# Draws icon.ico and icon.png from the app's own drawing code (ChipIcon in SuiteSupport.cs), so the exe's icon
# and the tray icon stay the same. Run it after changing that class:  .\make-icon.ps1
$ErrorActionPreference = 'Stop'
$source = Get-Content (Join-Path $PSScriptRoot 'SuiteSupport.cs') -Raw
$from = $source.IndexOf('    public static class ChipIcon')
$to = $source.IndexOf('    // Single frames from present times', $from)
if ($from -lt 0 -or $to -lt 0) { throw 'ChipIcon was not found in SuiteSupport.cs' }
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition $source.Substring($from, $to - $from)

$none = [ChipIcon]::Graphite
$sizes = 16, 20, 24, 32, 40, 48, 64, 128, 256
$images = foreach ($size in $sizes) {
    $bitmap = [ChipIcon]::Draw($size, $none, $none, [ChipIcon]::Orange, [System.Drawing.Color]::White, 1)
    $stream = New-Object IO.MemoryStream
    $bitmap.Save($stream, [System.Drawing.Imaging.ImageFormat]::Png)
    if ($size -eq 256) { [IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'icon.png'), $stream.ToArray()) }
    $bitmap.Dispose()
    , $stream.ToArray()
}

# .ico: a header, one 16-byte entry per size, then the PNG images.
$ico = New-Object IO.MemoryStream
$writer = New-Object IO.BinaryWriter $ico
$writer.Write([uint16]0); $writer.Write([uint16]1); $writer.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $side = [byte]($sizes[$i] % 256)
    $writer.Write($side); $writer.Write($side); $writer.Write([byte]0); $writer.Write([byte]0)
    $writer.Write([uint16]1); $writer.Write([uint16]32)
    $writer.Write([uint32]$images[$i].Length); $writer.Write([uint32]$offset)
    $offset += $images[$i].Length
}
foreach ($image in $images) { $writer.Write($image) }
$writer.Flush()
[IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'icon.ico'), $ico.ToArray())
'Wrote icon.ico and icon.png'
