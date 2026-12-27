# Developing Kinetik Stats

## Development

- Tools (all in `D:\apps`): .NET SDK 8.0.428 (`D:\apps\dotnet`), Python 3.12 (`D:\apps\Python312`, test runner only), NuGet cache `D:\apps\nuget\packages`.
- PresentMon 2.6.1 console (`D:\apps\presentmon\PresentMon-2.6.1-x64.exe`, MIT, Intel): a reference for checking frame timings and GPU busy. Not built into or shipped with Kinetik.
- Run `. .\scripts\env.ps1`, then `.\build-test.ps1`. It runs `tests\run-tests.py` and writes a numbered exe to the git-ignored `test\` folder.

## Building from source

It builds with the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`global.json` pins it); NuGet fetches LibreHardwareMonitorLib 0.9.6 and its dependencies. Run:

```bat
build.bat
```

This produces `KinetikStats.exe`: one exe with the app icon and the sensor library built in. Build files go to `%LOCALAPPDATA%\Kinetik\Build`, outside OneDrive. `build.bat package` also makes `KinetikStats.zip` (the exe and the license) for a release.

## Tests and packaging

`python tests/run-tests.py` runs the regression checks (no window opens). `build.bat package` builds the exe and makes the release zip, checking every file in it against its SHA-256 hash. The shared support code (`SuiteSupport.cs`) is compiled into the exe, so there's no extra DLL.

## Releases

Releases are built by GitHub Actions, not by hand. **Dev builds:** every push to the `dev` branch publishes a pre-release tagged `vX.Y.Z-dev.N` (X.Y.Z is the version in `KinetikStats.cs`, so bump it first for the next version). Pre-releases are not shown as the latest release, and the app offers them only to users who opt in to test versions. **Full releases:** bump the version in `KinetikStats.cs`, commit, then create and push a tag such as `v5.0.5` (it must match that version). `.github/workflows/release.yml` runs the tests, builds the single-file exe, runs `package.ps1` and `package-portable.ps1`, and attaches `KinetikStats.zip`, `KinetikStats-portable.zip`, their `.sha256` files and `release-manifest.json` to a GitHub release, with the exe checksums in the notes. CI builds are not code signed.
