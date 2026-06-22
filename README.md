# DaliMaster Desktop Application

> Windows desktop app to commission, address, control and monitor a DALI lighting
> installation through a DaliMaster gateway.

![status](https://img.shields.io/badge/status-stable-brightgreen)
![platform](https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-blue)
![framework](https://img.shields.io/badge/.NET-8.0-512BD4)
![license](https://img.shields.io/badge/license-Apache--2.0-blue)

DaliMaster is a WPF (.NET 8) application that connects to a
[DaliMaster gateway](https://github.com/trust-the-log/dalimaster-firmware) over
**USB-CDC** or **Wi-Fi/TCP** and provides a complete commissioning and control
workflow for DALI (IEC 62386) installations: discover and identify gear,
commission new devices, assign short addresses, manage groups and scenes, edit
device parameters, monitor the bus and update the gateway firmware.

---

## Features

- **Connect** over USB-CDC (serial) or Wi-Fi/TCP.
- **Commissioning** with three modes:
  - *Scan existing devices* — read and identify already-addressed gear
    (Device Type, version, GTIN, status).
  - *Commission new devices* — automatic search with **manual short-address
    assignment** (suggested free address, conflict check).
  - *Manual assignment* — re-address an existing device.
- **Devices, groups (16), scenes**, and per-device parameters (min/max,
  power-on, failure level).
- **DALI console** (raw frames), **live bus monitor**, **application log**.
- **Backup / restore** of the project to JSON.
- **OTA update** of the gateway firmware (over the protocol or over HTTP).
- **Localized UI** (English / Italian), light / dark / auto theme.
- **Smart serial-port picker** that recognizes the gateway by USB VID:PID and
  shows a friendly name.

---

## Supported Operating Systems

- **Windows 10 / 11, x64.**
- The app uses Windows-only APIs (serial ports, WMI). macOS and Linux are not
  supported.

---

## Dependencies

| Package | Version | Purpose |
| --- | --- | --- |
| WPF-UI | 3.0.5 | Fluent UI controls / theming |
| CommunityToolkit.Mvvm | 8.2.2 | MVVM (source-generated) |
| Microsoft.Extensions.DependencyInjection | 8.0.0 | DI container |
| Microsoft.EntityFrameworkCore.Sqlite | 8.0.6 | local project database |
| System.IO.Ports | 8.0.0 | USB-CDC serial link |
| System.Management | 8.0.0 | port discovery (WMI) |

Runtime: **.NET 8**. The self-contained build bundles the runtime; the
framework-dependent build requires the **.NET 8 Desktop Runtime**.

---

## Repository Structure

```
dalimaster-app/
├── DaliMaster.sln
├── DaliMaster.Protocol/        # framing/codec: COBS + CRC16 (no dependencies)
├── DaliMaster.Core/            # domain, DALI commands, services, EF Core
│   ├── Dali/                   # DALI opcodes & command builders
│   ├── Abstractions/           # link interfaces, connection settings
│   ├── Domain/                 # device / group / scene models
│   ├── Messages/               # protocol DTOs
│   ├── Data/                   # EF Core entities + DbContext (SQLite)
│   └── Services/               # parameter/group/scene/commission/OTA/backup
├── DaliMaster.Transport/       # serial (USB-CDC) + TCP links (Windows-only)
├── DaliMaster.App/             # WPF UI (MVVM, WPF-UI)
│   ├── Views/                  # XAML views
│   ├── ViewModels/             # view models
│   ├── Services/               # session, localization (Loc.cs), theme, settings
│   ├── Converters/             # value converters
│   └── Assets/                 # application icon
├── docs/
│   └── RELEASE_NOTES_v1.0.0.md
└── .github/                    # CI workflow + issue/PR templates
```

Architecture: `Protocol` → `Core` → `Transport` → `App`. The UI never depends on
transport details; links are resolved through `ILinkFactory`.

---

## Development Environment

- **.NET 8 SDK** (or newer).
- **Visual Studio 2022** (17.8+) with the *.NET desktop development* workload,
  or **VS Code** with the C# Dev Kit, or the **`dotnet` CLI**.
- Windows 10/11 x64.

---

## Installation & Build

### Run from source

```bash
git clone https://github.com/trust-the-log/dalimaster-app.git
cd dalimaster-app

dotnet restore
dotnet build -c Release
dotnet run --project DaliMaster.App
```

### Publish as a single executable (no .NET required on target)

```bash
dotnet publish .\DaliMaster.App\DaliMaster.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true
```

Output:

```
DaliMaster.App\bin\Release\net8.0-windows\win-x64\publish\DaliMaster.exe
```

A ready-made publish profile (`win-x64-single`) is included; in Visual Studio:
right-click `DaliMaster.App` → **Publish** → *win-x64-single*.

> For a smaller, framework-dependent build use `--self-contained false`
> (requires the .NET 8 Desktop Runtime on the target machine).
> Do not enable `PublishTrimmed`: trimming is not supported for WPF.

---

## Release Process

1. Update `CHANGELOG.md` (move *Unreleased* into a new version section).
2. Bump the version, commit, and tag: `git tag v1.0.0`.
3. Publish the single-file build (above) or let CI build it.
4. Create a GitHub Release for the tag and attach `DaliMaster.exe` plus the
   release notes from `docs/`.

---

## Usage Example

1. Connect the gateway over USB (select the **DaliMaster Gateway** port) or
   Wi-Fi (`<gateway-ip>:7000`), then click **Connect**.
2. Open **Commissioning**:
   - *Scan existing* to read installed gear, or
   - *Commission new* to address new devices (type the short address or accept
     the suggested free one).
3. Use **Devices** to set levels and parameters, **Groups** / **Scenes** to
   organize, **Monitor** to watch the bus live.
4. **Settings → Backup** to export the project to JSON; **OTA** to update the
   gateway firmware.

Language and theme are in **Settings → Appearance** and switch at runtime.

---

## Troubleshooting

| Symptom | Cause / fix |
| --- | --- |
| Gateway not in the port list | Press the refresh (↻) button; connect to the **native USB** port, not the UART/bridge port. |
| Connects over Wi-Fi but not USB | Select the *DaliMaster Gateway* / *USB Serial Device* port (the data channel), not the *CH343/USB-Enhanced-SERIAL* one (logs). |
| Port shows a generic name | Normal for composite CDC; the app recognizes the gateway by VID:PID `303A:4002` and labels it. |
| Some text stays in the other language | Status messages already shown are not retranslated until the next action; fixed labels switch immediately. |
| SmartScreen warns on first launch | Published builds are not code-signed; choose *Run anyway*, or sign the build for distribution. |
| No devices after scan | Verify the gateway is connected and the DALI bus is powered. |

---

## FAQ

**Do I need to install .NET?**
Not for the self-contained single-file build. The framework-dependent build
needs the .NET 8 Desktop Runtime.

**Which connection should I use?**
Either works. USB-CDC for a direct cable, Wi-Fi/TCP for remote access on the
same network.

**Can I add another language?**
Yes. Duplicate one of the dictionaries in `DaliMaster.App/Services/Loc.cs`,
translate every key (keys must be symmetric across languages), and call
`Loc.I.Set("xx")`.

**Where is my data stored?**
In `%AppData%\DaliMaster` (SQLite database and settings).

**Is the link secure?**
The control link is unauthenticated and unencrypted; use it on a trusted network
only. See [SECURITY.md](SECURITY.md).

---

## Contributing

Contributions are welcome — see [CONTRIBUTING.md](CONTRIBUTING.md) and the
[Code of Conduct](CODE_OF_CONDUCT.md).

## Security

See [SECURITY.md](SECURITY.md) for the disclosure process and security notes.

## License

Licensed under the [Apache License 2.0](LICENSE). DALI is a trademark of its
respective owner; this project is independent and not affiliated with, endorsed
by, or sponsored by any organization.
