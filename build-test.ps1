# Runs the tests, then builds a numbered exe into test\ (git-ignored).
#   .\build-test.ps1
# Existing exes are never overwritten or deleted.

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
Set-Location $root
. (Join-Path $root 'scripts\env.ps1')

function Invoke-Native {
    param([string]$Exe, [string[]]$Arguments)
    $previous = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    & $Exe @Arguments
    $code = $LASTEXITCODE
    $ErrorActionPreference = $previous
    if ($code -ne 0) { throw "$Exe $($Arguments -join ' ') failed with exit code $code" }
}

Write-Host '== Tests'
Invoke-Native 'python' @('-I', (Join-Path $root 'tests\run-tests.py'))

$test = Join-Path $root 'test'
New-Item -ItemType Directory -Force $test | Out-Null
$counter = Join-Path $test 'build-number.txt'
$last = 0
if (Test-Path $counter) { $last = [int](Get-Content $counter -TotalCount 1) }
# Never reuse a number that already has an exe, even if the counter was lost.
Get-ChildItem $test -Filter 'KinetikStats-b*.exe' | ForEach-Object {
    if ($_.BaseName -match '-b(\d+)$' -and [int]$Matches[1] -gt $last) { $last = [int]$Matches[1] }
}
$number = $last + 1
$tag = 'b{0:D3}' -f $number

Write-Host "== Build $tag"
$publish = Join-Path $env:LOCALAPPDATA 'Kinetik\Build\publish-test'
Invoke-Native 'dotnet' @('publish', (Join-Path $root 'KinetikStats.csproj'), '-c', 'Release', '-nologo', '-v', 'q',
    '-p:PublishSingleFile=true', '-o', $publish)

$output = Join-Path $test "KinetikStats-$tag.exe"
[System.IO.File]::Copy((Join-Path $publish 'KinetikStats.exe'), $output, $false)
Set-Content -Path $counter -Value $number -Encoding ascii

$size = (Get-Item $output).Length / 1MB
Write-Host ('== Built {0} ({1:N1} MB)' -f $output, $size)
