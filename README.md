# Quick IP Switcher

一个面向 Windows 的轻量、绿色便携 IPv4/DNS 配置切换器。界面参考 `Free IP Switcher`，支持选择网卡、自动或静态 IP、子网掩码、默认网关，以及自动或手动 DNS。

## 主要功能

- 选择需要修改的 Windows 网络适配器。
- 内置英语、简体中文、繁体中文、印地语、西班牙语、标准阿拉伯语、日语、韩语、法语、德语和俄语，默认使用英语。
- 可通过菜单栏的 `Language / 语言` 即时切换语言，选择会保存在本地配置中。
- IP 地址支持 DHCP 自动获取，或静态 IP、子网掩码、默认网关。
- 子网掩码默认留空，只有静态 IP 模式需要填写。
- DNS 支持自动获取，或手动设置首选和备用 DNS。
- 默认提供 5 个 SET，点击“添加新配置”可继续添加，最多 30 个。
- 双击 SET 标签、右键 SET 标签或点击“重命名配置”可以修改配置文件名称。
- “读取当前”可读取选中网卡当前设置。
- “应用”在配置有效时不显示额外确认；应用成功时静默完成，只在失败时弹出错误提示。
- Windows 网络命令输出会自动识别 UTF-8/本地编码，不再显示乱码；已经是 DHCP 时不会重复设置并误报失败。
- 应用后会同时通过 WMI 和 Windows 网络接口 API 回读，避免 DNS 已生效但 WMI 尚未刷新时产生误报。
- 切换为自动 DNS 时不会因受限的注册表视图而跳过操作，会实际执行现代 DNS 重置并通知 Windows 重新读取 DHCP DNS。
- IP、网关和 DNS 采用四段式输入，小数点由程序自动显示，不需要手动输入。
- 标题区域使用纯色绘制，并启用合成重绘、双缓冲和完整尺寸刷新，避免拖拽调整窗口时产生竖纹。
- SET 标签过多时可使用 `>` / `<` 按钮左右翻页。
- 设置页可选择 Activate 成功后是否显示提示、读取当前设置前是否询问、退出程序前是否询问。
- 设置页可开启或关闭“开机时自动启动”。
- 配置文件保存在 EXE 同目录的 `settings.xml`，不会写入 `%AppData%`。
- 首次运行新版时会自动迁移旧版 `%AppData%\QuickIpSwitcher` 配置，并清理旧配置文件。

## 下载

请从 [GitHub Releases](https://github.com/Kanon1982/Quick-IP-Switcher/releases/latest) 下载最新的绿色便携版压缩包。

## 运行

直接运行：

```text
dist\QuickIpSwitcher.exe
```

请先把压缩包完整解压到一个可写文件夹后再运行，不要直接在压缩包预览中启动 EXE。

程序需要管理员权限，启动时 Windows 会显示 UAC 确认窗口。写入网络设置使用 Windows 自带的 `netsh`，不依赖第三方程序。

这是绿色便携版：配置文件、自动保存临时文件和错误备份都位于 EXE 所在目录。卸载时直接删除整个程序文件夹即可。若开启了“开机时自动启动”，程序会使用一个可关闭的当前用户 Windows 启动项，这是开机自启功能所必需的系统入口。

## Windows 兼容性

- 程序目标为 **.NET Framework 3.5 / AnyCPU**。
- Windows 7 原生包含 .NET Framework 3.5，因此无需安装额外的软件包或第三方运行库。
- Windows 8、Windows 10、Windows 11 只有在“Windows 功能”中启用了 .NET Framework 3.5 后才能运行。可运行 `optionalfeatures.exe`，勾选 `.NET Framework 3.5 (包括 .NET 2.0 和 3.0)`。
- Windows 7 的生命周期已经结束。新系统上建议在网络设置修改前保留当前配置，或先使用 `Load Current` 保存一份可恢复的预设。

## 重新构建

在 PowerShell 中运行：

```powershell
.\build.ps1
```

构建脚本使用 Windows 自带的 .NET Framework 3.5 编译器，不需要 Visual Studio、npm 或第三方构建工具。

## 使用注意

- 修改网络设置需要管理员权限。
- 静态 IP 配置会关闭该网卡的 IPv4 DHCP。
- 开机自启动使用当前用户的 Windows 启动项；登录时可能显示 UAC 提示。
- 程序只修改 IPv4 和 IPv4 DNS，不修改代理、WINS 或工作组。
