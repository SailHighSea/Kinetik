# KinetikStats-portable.zip: the same exe as KinetikStats.zip plus an empty portable.txt, so it runs in portable mode
# from the moment it is unzipped (settings and data stay in KinetikStats-data next to the exe). Attach it to the release.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
Add-Type -AssemblyName System.IO.Compression.FileSystem
function Get-Sha256([string]$Path) {
    $stream = [IO.File]::OpenRead($Path)
    $sha = [Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', '') }
    finally { $stream.Dispose(); $sha.Dispose() }
}
$stage = Join-Path $PSScriptRoot ('.portable-' + [Guid]::NewGuid().ToString('N'))
$archive = Join-Path $PSScriptRoot 'KinetikStats-portable.zip'
try {
    New-Item -ItemType Directory -Path $stage | Out-Null
    foreach ($name in @('KinetikStats.exe', 'README.md', 'LICENSE')) {
        if (-not (Test-Path -LiteralPath $name -PathType Leaf)) { throw "Missing package input: $name" }
    }
    Copy-Item -LiteralPath 'KinetikStats.exe', 'README.md', 'LICENSE' -Destination $stage
    'Kinetik Stats portable mode: settings and data are kept in the KinetikStats-data folder next to the exe. Delete this file to go back.' | Set-Content -LiteralPath (Join-Path $stage 'portable.txt') -Encoding ASCII
    if (Test-Path -LiteralPath $archive) {
        $old = Join-Path $PSScriptRoot '..\Old Versions\releases'
        New-Item -ItemType Directory -Path $old -Force | Out-Null
        Copy-Item -LiteralPath $archive -Destination (Join-Path $old ('KinetikStats-portable-' + [Guid]::NewGuid().ToString('N') + '.zip'))
        Remove-Item -LiteralPath $archive -Force
    }
    [IO.Compression.ZipFile]::CreateFromDirectory($stage, $archive)
    $zip = [IO.Compression.ZipFile]::OpenRead($archive)
    try {
        foreach ($want in @('KinetikStats.exe', 'portable.txt', 'README.md', 'LICENSE')) {
            if (@($zip.Entries | Where-Object { $_.FullName -eq $want }).Count -ne 1) { throw "Missing or duplicate package entry: $want" }
        }
        $entry = $zip.GetEntry('KinetikStats.exe'); $stream = $entry.Open(); $hash = [Security.Cryptography.SHA256]::Create()
        try { $inZip = [BitConverter]::ToString($hash.ComputeHash($stream)).Replace('-', '') } finally { $stream.Dispose(); $hash.Dispose() }
    } finally { $zip.Dispose() }
    if ($inZip -ne (Get-Sha256 (Join-Path $PSScriptRoot 'KinetikStats.exe'))) { throw 'Portable exe differs from KinetikStats.exe' }
    ((Get-Sha256 $archive) + '  KinetikStats-portable.zip') | Set-Content -LiteralPath ($archive + '.sha256') -Encoding ASCII
    Write-Host "Verified $archive (portable)"
} finally {
    $rootPath = [IO.Path]::GetFullPath($PSScriptRoot).TrimEnd('\') + '\'
    if ([IO.Path]::GetFullPath($stage).StartsWith($rootPath, [StringComparison]::OrdinalIgnoreCase) -and (Test-Path -LiteralPath $stage)) { Remove-Item -LiteralPath $stage -Recurse -Force }
}
