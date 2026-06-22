# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.0.0] - 2026-06-21

### Added
- WPF desktop application (.NET 8, MVVM, WPF-UI) to commission and control DALI
  installations through a DaliMaster gateway.
- Connection over **USB-CDC** (serial) or **Wi-Fi/TCP**.
- Device discovery and identification (Device Type, version, GTIN, status).
- Commissioning module with three modes: scan existing devices, commission new
  devices with manual short-address assignment, and manual re-addressing.
- Groups, scenes and per-device parameters (min/max/power-on/failure level).
- DALI console (raw frames), live bus monitor and application log.
- Backup / restore of the project to JSON.
- OTA firmware update of the gateway (over the protocol or over HTTP).
- Full IT/EN localization, light/dark/auto theming, persisted settings.
- Serial-port picker that recognizes the gateway by USB VID:PID and shows a
  friendly name.

[Unreleased]: https://github.com/trust-the-log/dalimaster-app/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/trust-the-log/dalimaster-app/releases/tag/v1.0.0
