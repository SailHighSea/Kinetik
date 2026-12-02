# Dot-source this in every new PowerShell session:  . .\scripts\env.ps1
# All tools and caches live in D:\apps (NOT in the repo, NOT on C:).
$env:DOTNET_ROOT              = 'D:\apps\dotnet'
$env:DOTNET_CLI_HOME          = 'D:\apps\dotnet-home'
$env:NUGET_PACKAGES           = 'D:\apps\nuget\packages'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO            = '1'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
$env:PATH = "D:\apps\dotnet;D:\apps\Python312;$env:PATH"
Write-Host "Kinetik env ready. dotnet $(dotnet --version) from $env:DOTNET_ROOT"
