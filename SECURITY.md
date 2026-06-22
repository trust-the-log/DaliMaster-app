# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.0.x   | Yes       |
| < 1.0   | No        |

## Reporting a Vulnerability

Please **do not** open public issues for security vulnerabilities.

Report vulnerabilities privately through GitHub's
**[Private vulnerability reporting](https://docs.github.com/en/code-security/security-advisories/guidance-on-reporting-and-writing-information-about-vulnerabilities/privately-reporting-a-security-vulnerability)**
feature: open the **Security** tab of this repository and click
**"Report a vulnerability"**.

## Security Considerations for This Application

- The application stores its local project database (SQLite) and settings under
  the current user's `%AppData%\DaliMaster` folder. No credentials are stored in
  source control.
- The control link to the gateway (USB-CDC / TCP) is **unauthenticated and
  unencrypted** by design; use it only on a trusted local network.
- Published single-file builds are **not code-signed**; Windows SmartScreen may
  warn on first launch. Code signing is recommended for wider distribution.
