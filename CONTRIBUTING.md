# Contributing to DaliMaster Desktop Application

Thanks for your interest in improving DaliMaster! Contributions of all kinds are
welcome: bug reports, documentation, translations, and code.

## Code of Conduct

This project follows the [Contributor Covenant](CODE_OF_CONDUCT.md). By
participating you are expected to uphold it.

## Development Setup

1. Install the **.NET 8 SDK** (or newer) and Windows 10/11 x64.
2. Clone the repository and open `DaliMaster.sln` in Visual Studio 2022
   (or use the CLI).
3. Restore & build: `dotnet build -c Debug`
4. Run: `dotnet run --project DaliMaster.App`

## Project Layout

- `DaliMaster.Protocol` — framing/codec (COBS + CRC16), no dependencies.
- `DaliMaster.Core` — domain, DALI command set, services, EF Core (SQLite).
- `DaliMaster.Transport` — serial (USB-CDC) and TCP links (Windows-only).
- `DaliMaster.App` — WPF UI (MVVM, WPF-UI), localization, DI.

## Branching & Commits

- Branch from `main`: `git checkout -b feat/short-description`.
- [Conventional Commits](https://www.conventionalcommits.org/) are encouraged
  (e.g. `feat: add manual short-address assignment`).
- One logical change per pull request.

## Pull Request Checklist

- [ ] `dotnet build -c Release` succeeds with no new warnings.
- [ ] UI strings are added to **both** language dictionaries in
      `DaliMaster.App/Services/Loc.cs` (keep IT/EN symmetric).
- [ ] No secrets or personal data are committed.
- [ ] You updated `CHANGELOG.md` under the *Unreleased* section.

## Coding Style

- C# 12 / .NET 8, nullable enabled.
- MVVM with CommunityToolkit.Mvvm (`[ObservableProperty]`, `[RelayCommand]`).
- Keep platform-specific (WMI/serial) code in `DaliMaster.Transport`.

## Adding a Language

Clone one of the dictionaries in `Loc.cs`, translate every key, and switch with
`Loc.I.Set("xx")`. Keys must exist in every language (symmetry is required).

## License

By contributing, you agree that your contributions will be licensed under the
[Apache License 2.0](LICENSE).
