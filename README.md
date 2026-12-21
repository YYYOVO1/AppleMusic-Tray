# Apple Music Tray

Windows 版 Apple Music 的独立托盘助手。点击主窗口右上角的 × 后隐藏窗口，音乐继续播放。无需安装桌面歌词，也无需修改 Apple Music 文件。

## 使用

1. 在 Windows 11 x64 上下载 [MusicTray.exe](./MusicTray.exe)，打开文件页后选 Download raw file。程序未签名，也可以参考下方说明自行编译。
2. 双击启动助手，再打开 Apple Music。如果已经在播放，助手会自动识别窗口。
3. 点击 × 收到托盘。单击托盘图标恢复窗口，右键可隐藏窗口、退出 Apple Music 或停用助手。图标可能在任务栏的隐藏图标中。

如需开机启动，请按 Win + R，输入 shell:startup，在打开的文件夹里创建指向程序的快捷方式，命名为 Apple Music Tray Helper。停用助手时会尝试删除该同名快捷方式。

## 构建

在安装了 .NET Framework 4.8 的 64 位 Windows 中，打开项目目录的 PowerShell，执行以下命令。请先退出正在运行的同路径助手。

~~~powershell
.\build.ps1
~~~

脚本使用系统自带的 C# 编译器生成 MusicTray.exe。本次随仓库提供的可执行文件 SHA-256 为

~~~text
FFDC54E9F9769AAF37CC55154677859C13633C16D496589CFCCB18E41AC9A34A
~~~

## 工作方式和限制

助手通过 Windows UI Automation 定位主窗口关闭按钮，在按钮上方放置透明点击区域。仅处理鼠标点击，Alt + F4 和应用菜单的退出命令仍可关闭播放器。窗口布局或 Apple Music 更新可能影响定位。若图标消失且窗口仍隐藏，可尝试重新打开 Apple Music。
