# DaliMaster Desktop Application v1.0.0

First public release of the DaliMaster desktop application.

## Highlights
- Connect to a DaliMaster gateway over USB-CDC or Wi-Fi/TCP.
- Discover and identify addressed devices; commission new ones with manual or
  suggested short-address assignment; re-address existing devices.
- Manage groups, scenes and device parameters.
- Raw DALI console, live bus monitor, application log.
- JSON backup/restore, gateway OTA update.
- IT/EN UI, light/dark/auto themes.

## Requirements
- Windows 10/11 x64.
- Self-contained single-file build runs without installing .NET; the
  framework-dependent build requires the .NET 8 Desktop Runtime.

## Build / publish
- Build: `dotnet build -c Release`
- Single-file: `dotnet publish .\DaliMaster.App\DaliMaster.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true`

## Known limitations
- The control link is unauthenticated; use on a trusted network only.
- Published builds are not code-signed (SmartScreen may warn on first launch).
