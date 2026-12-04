[English](README.md) | [简体中文](README.zh-CN.md)

# Quick IP Switcher

A lightweight, portable IPv4 and DNS profile switcher for Windows. The interface is inspired by Free IP Switcher and supports adapter selection, automatic or static IP addresses, subnet masks, default gateways, and automatic or manual DNS servers.

**Current version: v1.1.2**

## Download and choose the correct build

Download from [GitHub Releases](https://github.com/Kanon1982/Quick-IP-Switcher/releases/latest).

| Operating system | Recommended file | Runtime |
| --- | --- | --- |
| Windows 10 22H2 / Windows 11 | `QuickIpSwitcher_i86_x64_win10-win11.exe` | .NET Framework 4.8 |
| Windows 7 | `QuickIpSwitcher_i86_x64_win7.exe` | .NET Framework 3.5, included with Windows 7 |

Each download is a standalone portable EXE. ZIP packages are no longer published.

## What's new in v1.1.2

- Proxy configuration now uses two mutually exclusive radio options: use the specified proxy server or do not use a proxy server.
- Proxy address and port fields are enabled only when the manual proxy option is selected.
- Improved percentage-based layout behavior across 4K and 2K monitors with different display scaling.
- The notification-area icon remains visible while the main window is open or minimized.
- Field labels are clearer, including appended colons and consistent single-line input borders.

## Version differences

| Version | Runtime | Main differences |
| --- | --- | --- |
| v1.0.0 | .NET Framework 3.5 | Initial GitHub release with 11 languages, portable settings, 30 SET profiles, tray-free window handling, and automatic/static IP/DNS switching |
| v1.0.1 | .NET Framework 3.5 | Added minimize-to-notification-area, configurable close-button behavior, optional administrator-privilege startup, tray menu, and translations for all new controls |
| v1.1.0 | .NET Framework 4.8 by default | Added a Win10/11-focused .NET Framework 4.8 build and retained a separate .NET Framework 3.5 build for Windows 7; no functionality was removed |
| v1.1.1 | .NET Framework 4.8 by default | Stores a separate network adapter and proxy configuration in every SET; switching SETs switches the selected adapter, while applying a SET updates the current user's LAN proxy |
| v1.1.2 | .NET Framework 4.8 by default | Added explicit proxy/no-proxy radio options, improved mixed-DPI and multi-monitor layout behavior, kept the tray icon visible at all times, and refined field labels and proxy inputs |

## Features

- Each SET stores its own Windows network adapter, so different profiles can target Ethernet, Wi-Fi, or other adapters independently.
- Minimize the window to the Windows notification area without closing the application.
- Choose whether the window close button minimizes to the notification area or exits the application.
- Built-in support for English, Simplified Chinese, Traditional Chinese, Hindi, Spanish, Modern Standard Arabic, Japanese, Korean, French, German, and Russian.
- Switch languages immediately from `Language / 语言`; the selection is saved and restored on the next launch.
- Configure an IP address automatically through DHCP or manually specify the IP address, subnet mask, and default gateway.
- Configure DNS automatically or manually specify preferred and alternate DNS servers.
- Configure a proxy server independently for each SET, including address, port, and enabled state.
- Provides five initial SETs and supports adding up to 30 configurable profiles.
- Rename a SET by clicking Rename, double-clicking its label, or using the right-click menu.
- Load the selected adapter's current network configuration.
- Apply valid settings without an extra confirmation prompt. Successful operations complete silently; failures show a readable error.
- Decode Windows network-command output correctly instead of displaying garbled text.
- Verify changes through WMI and the Windows network API to avoid false failures caused by delayed status updates.
- Four-segment IPv4 input fields display the decimal points automatically.
- Prevent resize artifacts with solid-color rendering, compositing, double buffering, and complete resize redraws.
- Use the `<` and `>` buttons to select the previous or next SET; the tab strip scrolls automatically when needed.
- Optionally prompt before loading current settings or exiting, and optionally hide successful Apply notifications.
- Enable or disable automatic startup with Windows, including an optional elevated startup mode that uses Windows Task Scheduler.
- Keep all application data in the same directory as the executable.

## Languages

- English
- 简体中文
- 繁體中文
- हिन्दी
- Español
- العربية
- 日本語
- 한국어
- Français
- Deutsch
- Русский

English is the default language. All translations are compiled into the executable; no external language files are required.

## Run the application

1. Place the downloaded EXE in a writable folder.
2. Run `QuickIpSwitcher_i86_x64_win10-win11.exe` or `QuickIpSwitcher_i86_x64_win7.exe` as appropriate.
3. Accept the Windows UAC administrator prompt.
4. Select the target network adapter and configure IP and DNS settings.
5. Click Apply. The selected adapter is saved with that SET.

The application requires administrator privileges because changing network settings requires elevation. Network changes use Windows' built-in `netsh` and management APIs.

## Portable data

This is a portable application:

- `settings.xml` is created next to the application EXE.
- Temporary save files and recovery copies remain in the same directory.
- No configuration is stored in `%AppData%`.
- On first launch, a legacy `%AppData%\QuickIpSwitcher` configuration is migrated automatically when present.
- To uninstall, close the application and delete its folder.

If automatic startup is enabled, the application creates a removable entry under the current user's Windows startup registry key. Disable automatic startup before deleting the folder if this entry is no longer needed.

## Windows compatibility

- Default runtime target: **.NET Framework 4.8 / AnyCPU**
- Windows 10 22H2 includes .NET Framework 4.8.
- Windows 11 includes .NET Framework 4.8 or 4.8.1 and can run the default build directly.
- Windows 7 requires .NET Framework 4.8 to be installed for the default build.
- A legacy .NET Framework 3.5 build remains available for Windows 7 using `.\build-win7.ps1`.
- The application modifies IPv4 addresses, gateways, and IPv4 DNS settings only.

## Build from source

Run PowerShell in the repository root:

```powershell
.\build.ps1
```

The default build targets .NET Framework 4.8 and uses the C# compiler included with Windows. Visual Studio, npm, or other third-party build tools are not required.

The generated files are placed in `dist/`.

To build the legacy Windows 7-compatible .NET Framework 3.5 version:

```powershell
.\build-win7.ps1
```

## Notes

- Network changes require administrator permissions.
- Static IP configuration disables IPv4 DHCP for the selected adapter.
- Automatic startup uses a Windows startup entry and may show a UAC prompt at sign-in.
- Windows LAN proxy settings apply to the current Windows user rather than to one network adapter.
- The application does not modify WINS, workgroup, or other non-IPv4 settings.

[English](README.md) | [简体中文](README.zh-CN.md)
