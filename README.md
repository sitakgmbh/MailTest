# MailTest

A simple Windows desktop app (WinForms, .NET Framework 4.8) for testing SMTP mail delivery with full control over encryption and authentication — without [Firlefanz](https://de.wikipedia.org/wiki/Firlefanz). Built to quickly diagnose SMTP connection issues without digging through PowerShell scripts or third-party mail clients.

## Features

- Send a test email through any SMTP server
- Choose the encryption mode explicitly:
  - **None** — unencrypted (e.g. port 25)
  - **STARTTLS** — explicit TLS, negotiated after connecting (typically port 587)
  - **TLS/SSL** — implicit TLS, encrypted from the start of the connection (typically port 465)
- Optional authentication (username/password), toggleable independently of encryption
- Input validation with clear error messages and focus on the invalid field
- Built on [MailKit](https://github.com/jstedfast/MailKit) and [MimeKit](https://github.com/jstedfast/MimeKit) — no reliance on the obsolete `System.Net.Mail.SmtpClient`

## Why this exists

`System.Net.Mail.SmtpClient` (the built-in .NET class) only supports STARTTLS and has no real support for implicit TLS (port 465), which makes it unreliable for testing modern SMTP servers. This tool uses MailKit instead, which handles all three encryption modes correctly and gives much more accurate error messages when something goes wrong.

## Screenshot

![MailTest Screenshot](screenshot.png)

## Requirements

- Windows
- [.NET Framework 4.8](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48) (included by default on current Windows versions)

## Download

Grab the latest build from the [Releases page](https://github.com/sitakgmbh/MailTest/releases/latest).

## Building from source

1. Clone the repository
2. Open `MailTest.sln` in Visual Studio
3. Restore NuGet packages (MailKit, MimeKit — restored automatically on build)
4. Build in `Release` configuration

## Usage

1. Enter sender and recipient email addresses
2. Enter the SMTP server and port
3. Select the encryption mode (None / STARTTLS / TLS)
4. If the server requires login, check **Authentication** and enter username/password
5. Click **Send**

## License

This project is licensed under the [MIT License](LICENSE).

## Disclaimer

This tool is intended for testing and diagnostic purposes.