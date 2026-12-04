[English](README.md) | [简体中文](README.zh-CN.md)

# Quick IP Switcher

一个面向 Windows 的轻量、绿色便携 IPv4/DNS 配置切换器。界面参考 Free IP Switcher，支持选择网卡、自动或静态 IP、子网掩码、默认网关，以及自动或手动 DNS。

**当前版本：v1.1.2**

## 下载与版本选择

请从 [GitHub Releases](https://github.com/Kanon1982/Quick-IP-Switcher/releases/latest) 下载。

| 操作系统 | 推荐文件 | 运行环境 |
| --- | --- | --- |
| Windows 10 22H2 / Windows 11 | `QuickIpSwitcher_i86_x64_win10-win11.exe` | .NET Framework 4.8 |
| Windows 7 | `QuickIpSwitcher_i86_x64_win7.exe` | Windows 7 自带的 .NET Framework 3.5 |

每个版本均为独立的绿色便携 EXE，不再提供 ZIP 压缩包。

## v1.1.2 新变化

- Proxy Server 改为两个互斥单选项：使用指定代理服务器，或不使用代理服务器。
- 只有选择手动代理时，Address 和 Port 才可编辑。
- 优化 4K、2K 及不同显示缩放比例下的百分比布局和跨屏显示。
- 主窗口打开或最小化时，通知区域图标始终保持显示。
- 完善字段冒号、代理输入框边框和垂直对齐。

## 版本区别

| 版本 | 运行环境 | 主要区别 |
| --- | --- | --- |
| v1.0.0 | .NET Framework 3.5 | 首个 GitHub 发布版本，包含 11 种语言、绿色配置、最多 30 个 SET，以及自动/静态 IP 和 DNS 切换 |
| v1.0.1 | .NET Framework 3.5 | 新增最小化到通知区域、可配置的关闭按钮行为、管理员权限开机自启、托盘菜单，并补齐新增功能的全部翻译 |
| v1.1.0 | 默认 .NET Framework 4.8 | 新增面向 Windows 10/11 的 .NET 4.8 默认版本，同时保留面向 Windows 7 的 .NET 3.5 兼容版本，原有功能未删除 |
| v1.1.1 | 默认 .NET Framework 4.8 | 每个 SET 独立保存网络适配器和代理配置；切换 SET 时自动切换网卡，应用 SET 时更新当前 Windows 用户的局域网代理 |
| v1.1.2 | 默认 .NET Framework 4.8 | 新增代理/不使用代理互斥选项，优化多显示器与混合 DPI 布局，托盘图标常驻，并完善字段标签和代理输入框 |

## 主要功能

- 每个 SET 独立保存自己的 Windows 网络适配器，因此不同配置可以分别指向以太网、WLAN 或其他网卡。
- 点击最小化后驻留 Windows 通知区域，不退出程序。
- 可选择点击右上角关闭按钮时最小化到通知区域，或直接退出程序。
- 内置英语、简体中文、繁体中文、印地语、西班牙语、标准阿拉伯语、日语、韩语、法语、德语和俄语，默认使用英语。
- 可通过菜单栏的 `Language / 语言` 即时切换语言，选择会保存在本地配置中。
- IP 地址支持 DHCP 自动获取，或静态 IP、子网掩码、默认网关。
- 子网掩码默认留空，只有静态 IP 模式需要填写。
- DNS 支持自动获取，或手动设置首选和备用 DNS。
- 每个 SET 可独立配置代理服务器，包括地址、端口和是否启用。
- 默认提供 5 个 SET，点击“添加新配置”可继续添加，最多 30 个。
- 双击 SET 标签、右键 SET 标签或点击“重命名配置”可以修改配置文件名称。
- “读取当前”可读取选中网卡当前设置。
- “应用”在配置有效时不显示额外确认；应用成功时静默完成，只在失败时弹出错误提示。
- Windows 网络命令输出会自动识别 UTF-8/本地编码，不再显示乱码。
- 应用后会同时通过 WMI 和 Windows 网络接口 API 回读，避免状态刷新延迟造成误报。
- 切换为自动 DNS 时不会因受限的注册表视图而跳过操作，会实际通知 Windows 重新读取 DHCP DNS。
- IP、网关和 DNS 采用四段式输入，小数点由程序自动显示，不需要手动输入。
- 标题区域使用纯色绘制，并启用合成重绘、双缓冲和完整尺寸刷新，避免拖拽调整窗口时产生竖纹。
- 使用 `>` / `<` 按钮选择上一条或下一条 SET；标签过多时列表会自动滚动。
- 设置页可选择应用成功后是否显示提示、读取当前设置前是否询问、退出程序前是否询问。
- 设置页可开启或关闭“开机时自动启动”，并可选择使用任务计划程序以管理员权限自动启动。
- 配置文件保存在 EXE 同目录的 `settings.xml`，不会写入 `%AppData%`。
- 首次运行新版时会自动迁移旧版 `%AppData%\QuickIpSwitcher` 配置，并清理旧配置文件。

## 语言

- English（英语）
- 简体中文
- 繁體中文
- हिन्दी（印地语）
- Español（西班牙语）
- العربية（标准阿拉伯语）
- 日本語（日语）
- 한국어（韩语）
- Français（法语）
- Deutsch（德语）
- Русский（俄语）

默认语言为英语。所有语言文本均编译进 EXE，不需要额外的语言文件。

## 运行

1. 将下载的 EXE 放入一个可写文件夹。
2. 根据系统运行 `QuickIpSwitcher_i86_x64_win10-win11.exe` 或 `QuickIpSwitcher_i86_x64_win7.exe`。
3. 在 Windows UAC 提示中允许管理员权限。
4. 选择网络适配器并配置 IP、DNS。
5. 点击“应用”；当前选择的网络适配器会随该 SET 一起保存。

程序需要管理员权限，启动时 Windows 会显示 UAC 确认窗口。写入网络设置使用 Windows 自带的管理 API 和 `netsh`。

## 绿色便携存储

- `settings.xml` 生成在程序 EXE 同目录。
- 自动保存临时文件和错误备份也位于 EXE 所在目录。
- 不向 `%AppData%` 写入新的配置。
- 首次运行新版时会自动迁移旧版 `%AppData%\QuickIpSwitcher` 配置。
- 卸载时关闭程序并删除整个程序文件夹即可。

如果启用了“开机时自动启动”，程序会使用当前用户的 Windows 启动项。不再需要时，请先在设置中关闭开机自启，再删除程序文件夹。

## Windows 兼容性

- 默认程序目标为 **.NET Framework 4.8 / AnyCPU**。
- Windows 10 22H2 自带 .NET Framework 4.8。
- Windows 11 自带 .NET Framework 4.8 或 4.8.1，可直接运行默认版本。
- Windows 7 使用默认版本时需要安装 .NET Framework 4.8。
- 源码仍保留 .NET Framework 3.5 兼容构建，可通过 `.\build-win7.ps1` 生成。
- 程序只修改 IPv4 地址、网关和 IPv4 DNS。

## 重新构建

在仓库根目录运行 PowerShell：

```powershell
.\build.ps1
```

默认构建目标为 .NET Framework 4.8，使用 Windows 自带的 C# 编译器，不需要 Visual Studio、npm 或其他第三方构建工具。

构建结果生成在 `dist/` 目录。

如需生成 Windows 7 兼容的 .NET Framework 3.5 版本：

```powershell
.\build-win7.ps1
```

## 使用注意

- 修改网络设置需要管理员权限。
- 静态 IP 配置会关闭该网卡的 IPv4 DHCP。
- 开机自启动使用当前用户的 Windows 启动项；登录时可能显示 UAC 提示。
- Windows 局域网代理设置应用于当前 Windows 用户，而不是单独应用于某个网卡。
- 程序不修改 WINS、工作组或其他非 IPv4 网络设置。

[English](README.md) | [简体中文](README.zh-CN.md)
