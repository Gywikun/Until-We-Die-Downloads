# 《誓死坚守》战役扩展安装与排错

[返回下载首页](README.md) · [复制 AI 指令](#交给-ai-处理) · [更新记录](CHANGELOG.md) · [启动文件与关卡](README.md#选择关卡)

**买了 Steam 版，解压后还是原版？** 如果以前没有成功进入过 MOD，先用新玩家包。手动包能解压出 `BepInEx` 文件夹，但缺少加载器时，游戏不会读取里面的插件。请保留现有文件，先让安装助手检查。

## 第一步　选一个包

适用环境为自有的《誓死坚守》Windows x64 原版和 .NET Framework 4.7.2 或更新版本。请先确认原版能正常启动，然后退出游戏，保持 Steam 登录。

| 你的情况 | 下载 | 解压后打开 |
| --- | --- | --- |
| 第一次安装、只玩过原版，或之前只解压了 MOD | [新玩家一键安装包](https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip) | `Install.exe` |
| 以前能玩战役扩展，或已经装好 BepInEx 6 IL2CPP x64 | [老玩家更新包](https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip) | `Update.exe` |

这两个 ZIP 都是**约 20 KB 的在线安装助手**。它们按需获取已发布的 E 版插件（约 18.8 MB）。新装时还可能下载加载器和 Unity 基础库（合计约 42 MB）。如果已装 E 版且只想更新中文启动提示，运行更新助手即可，现有插件校验一致时会跳过下载。

不要下载 GitHub 自动生成的 `Source code` 或 `Code → Download ZIP`。程序尚未签名，如系统显示“未知发布者”，请先对照下方 SHA-256 核实来源。请勿关闭安全防护。安装助手无需输入 Steam 账号或密码。

## 第二步　确认游戏位置

1. 将下载的 ZIP **完整解压到独立空文件夹**，例如桌面上的“战役扩展安装”。不要在压缩软件内双击程序，也不用手动覆盖游戏目录。
2. 打开所选助手。如果自动显示了游戏路径，请核对。路径为空、游戏移过盘或装有多份副本时，在 Steam 库右键《誓死坚守》，打开 **管理 → 浏览本地文件**。
3. 在打开的文件夹里应当同时看到 `Until We Die.exe`、`Until We Die_Data`、`UnityPlayer.dll` 和 `GameAssembly.dll`。复制地址栏路径粘贴到助手，或者点击“浏览…”选择该文件夹。不要再点进 `Until We Die_Data`、`BepInEx` 或 `plugins`。
4. 点击 **开始安装** 或 **备份并更新**。等出现成功提示再关闭程序。写入期间不要启动游戏。更新助手不会替换已有加载器。

## 第三步　进入 MOD

成功后，助手会尝试在资源管理器里选中 **`三关选关.bat`**。双击它，进入游戏设置，点击场景名称切换关卡。首次启动会生成文件，请耐心等待。直接在 Steam 点“开始游戏”可能沿用上一次原版进度。

| 想玩什么 | 在游戏目录双击 |
| --- | --- |
| 在游戏内选关 | `三关选关.bat` |
| 第二关，守卫革命广场 | `第二关·革命广场.bat` |
| 第三关，从第一天开局 | `第三关·万足渡河.bat` |
| 直接练习母皇决战 | `驮城母皇·决战演练.bat` |

切换启动文件前请先退出游戏。第二关、第三关和演练进度分别保存。想保留现有进度时，请勿点击“重新开始”。

## 下载失败怎么办

可以通过浏览器下载下表中需要的原始 ZIP，再将它们和解压后的 `Install.exe` 或 `Update.exe` 放在**同一个文件夹**。保留表中的英文文件名，**这些依赖 ZIP 不要解压**，然后重新运行助手。浏览器若自动加了 ` (1)`，请先核对文件再改回原名。

| 文件 | 什么时候需要 |
| --- | --- |
| [Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip](https://github.com/Gywikun/Until-We-Die-Downloads/releases/download/v1.2.1-E/Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip) | 提示战役扩展 E 版下载失败。新装和升级都可使用。 |
| [BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794+54792c7.zip](https://builds.bepinex.dev/projects/bepinex_be/794/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794%2B54792c7.zip) | 新装缺少加载器时需要，文件名保留加号。 |
| [2019.4.26.zip](https://unity.bepinex.dev/libraries/2019.4.26.zip) | 新装提示缺少 Unity 2019.4.26 基础库时需要。其他 Unity 版本由加载器首次启动时处理。 |

程序会先校验本地文件。出现 SHA-256 不匹配时，请将损坏的 ZIP 移出安装助手所在的文件夹，再从上表重新下载。不要从陌生网站单独下载 DLL。

## 常见中文提示

| 提示或现象 | 可以这样处理 |
| --- | --- |
| 找不到 Until We Die.exe | 重新从 Steam 打开游戏文件夹，选择能直接看到 EXE 的那一层。 |
| 游戏本体不完整 | 先退出游戏，在 Steam 属性的“已安装文件”里验证游戏文件，再确认原版能正常启动。 |
| 缺少 winhttp.dll、doorstop_config.ini、BepInEx 核心或 dotnet | 使用新玩家包检查。若已有文件与指定加载器冲突，助手会停止。先备份原环境，核对是否装过其他加载器。 |
| 已有加载器停用或指向其他插件 | 核对原有加载器配置。需要 BepInEx 6 Unity.IL2CPP win-x64。不能用 BepInEx 5、Mono 或 x86 版。 |
| 其他位置已有同名插件 | 退出游戏，在 `BepInEx\plugins` 及子目录中查找 `UntilWeDie.StoryExpansion.dll`。把重复的旧副本备份到游戏目录外，再更新。 |
| 缺少战役扩展插件 | 检查 `BepInEx\plugins\StoryExpansion\UntilWeDie.StoryExpansion.dll` 是否存在。加载器已装好时，使用更新包补装。 |
| 没有写入权限或文件被占用 | 退出游戏及其他安装助手，检查磁盘空间、游戏和备份目录的写入权限，必要时用 Steam 移动到可写的游戏库。 |
| 安装成功但只能进原版 | 完全退出游戏，双击游戏目录内的 `第二关·革命广场.bat`。查看本次启动有无生成或更新 `BepInEx\LogOutput.log`，并搜索 `Loading [Until We Die Story Expansion 1.2.1]`。 |
| 看到版本 1.2.1 或“公开测试版” | E 版插件日志显示 1.2.1，旧手动包的说明仍有测试版字样。可用下方插件哈希核实。 |

中文提示覆盖安装助手和四个启动脚本。Windows、Steam、Unity 和 BepInEx 的原始系统消息及日志可能仍是英文。

## 备份与恢复

助手写入前会把已有的目标插件、同名启动脚本、安装说明和 `BepInEx\saves` 内的文件复制到独立备份。复制失败会停止安装。助手不会改写存档。备份范围不包括 Steam 云存档或其他 MOD 的独立数据。

把下列路径粘贴到资源管理器地址栏，打开对应安装时间的文件夹。

```text
%LOCALAPPDATA%\UntilWeDie-StoryExpansion\Backups
```

如果写入中途发生错误，助手会尝试撤销已写入的文件。若程序被强制关闭，或提示未能全部还原，请退出游戏，把当前插件、脚本和存档另行备份到游戏目录外。按 `安装清单.txt` 恢复标为“替换”的原文件。标为“新增”的文件只在确认其他 MOD 不依赖它们时移出。仅在确有需要时恢复相符的存档，避免覆盖较新的进度。

## 核对 SHA-256

在下载文件夹打开 PowerShell，运行 `Get-FileHash -Algorithm SHA256 -Path *.zip`，按文件名比对完整哈希。

| 文件 | SHA-256 |
| --- | --- |
| `UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip` | `55BD7847EF4694DB1F8DD7F47CA6D0AFA984CB7534600ADFE202C6B417E0CE4D` |
| `UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip` | `2A25CC0A36BF4D6A4AF286FFE06F2FE38B1170D76D0FAC3E7A82BF11F89F9D9C` |
| E 版插件原包 | `D391279045C9D2818530CB6FD47B2B57E676264E9462C5D8E4BE2ECD6E924317` |
| BepInEx 6 构建 794 原包 | `0DB23E255F957D8C8E1EB5FA4C3A02487B14B9440EB2864ABF30E9EC76CA1F60` |
| Unity 2019.4.26 原包 | `DD6CFB2DB198030CDA1AFC09CA0B3346A7C810B4CF40429F829834C98FF9503F` |
| `UntilWeDie.StoryExpansion.dll` | `087793C6AB9430609647A72CE8D961CE224AFDDB73E1A82EB4769401A46B40F7` |

## 交给 AI 处理

选最符合情况的一段，点击代码框右上角的复制按钮，粘贴到 Codex 等能访问本机文件的 AI 助手对话框。**不要粘贴到 PowerShell 或命令提示符。**

安装助手使用图形界面，没有静默安装参数。AI 无法操作窗口时，请按它的提示点击。普通聊天助手可以根据打码截图指导你排查。

### 首次安装

适合第一次安装或以前只解压过手动包的玩家。

```text
请帮我给 Windows 上的 Steam 版《誓死坚守》首次安装战役扩展。
先读 https://github.com/Gywikun/Until-We-Die-Downloads/blob/main/INSTALL.md
1. 从 Steam 游戏库找到含 Until We Die.exe 和 Until We Die_Data 的目录。如果有多份副本请让我确认。游戏还在运行就等我保存退出。
2. 检查加载器和现有插件。只有 BepInEx 文件夹也可能缺少加载器。如果已能正常加载 MOD，请先说明情况，避免重复安装。
3. 从教程的新玩家链接下载 ZIP，核对 SHA-256 后解压到独立空目录，运行 Install.exe，核对游戏目录并点击“开始安装”。
4. 下载依赖失败时，只从教程列出的地址获取缺少的 ZIP，校验后保持原名、不解压，放在 Install.exe 旁重试。
5. 校验不符或发现冲突就停止。保留原存档和其他 MOD，不关闭系统防护。
6. 核对插件哈希和四个启动脚本，指出“三关选关.bat”的位置。不要开新局。不能操作窗口时告诉我下一步点哪里，未启动游戏请注明。
```

### 老玩家更新

适合之前已经能正常进入 MOD 的玩家。

```text
请帮我把 Windows 上的 Steam 版《誓死坚守》战役扩展更新到下载仓库的最新正式版。
先读 https://github.com/Gywikun/Until-We-Die-Downloads/blob/main/INSTALL.md
1. 在 Steam 游戏库定位游戏目录，确认游戏已退出。发现多个副本、重复插件、疑似开发版或加载器冲突，先停下让我确认，不要强制结束游戏或直接覆盖。
2. 检查 BepInEx 6 IL2CPP x64、现有插件和启动脚本。如果已经是当前正式版且中文脚本齐全，直接报告。加载器缺失时先说明情况。
3. 只从教程下载老玩家更新包，比对 ZIP 的 SHA-256。校验通过后解压到独立空目录，运行 Update.exe，确认路径，点击“备份并更新”。
4. 保留现有加载器、所有存档和其他 MOD。核对本次安装清单、旧插件和已有 MOD 存档的备份，检查新插件哈希和四个启动脚本。
5. 用中文报告版本、备份位置和验证结果。不要打开旧存档或重新开始。无法操作窗口时指导我点击，未完成的步骤请注明。
```

### 安装后打不开或只能玩原版

这段指令只让 AI 检查原因。你可以在末尾补充报错文字，或附一张遮住个人信息的截图。

```text
我的 Steam 版《誓死坚守》装了战役扩展后打不开，或者进去还是原版。请先只读排查。
参考 https://github.com/Gywikun/Until-We-Die-Downloads/blob/main/INSTALL.md
1. 找到 Steam 实际启动的游戏目录，检查是否多解压了一层，启动脚本是否与 Until We Die.exe 同级。
2. 检查 winhttp.dll、doorstop_config.ini 的启用状态和目标、BepInEx 6 IL2CPP x64 核心、dotnet\coreclr.dll，以及插件路径、哈希和重复副本。
3. 核对 BepInEx\LogOutput.log 的时间，查看最近一次启动是否加载 Story Expansion 及其报错。日志过旧或不存在时说明证据不足。
4. 不要删除文件、运行安装程序、改动存档或关闭安全防护。请只摘录必要且打码的报错，不上传完整日志。
5. 用中文告诉我已确认的问题、判断依据和最小修复步骤。需要改动文件时，先说明影响和备份办法，等我确认。
```

## 仍然打不开

请在[玩家反馈](README.md#玩家反馈)或原视频评论区说明使用的新装包或更新包、在哪一步出错、是否能启动原版。附上打码的报错窗口和游戏目录截图。如有日志，只截取错误附近几行。请遮住用户名和个人路径，不要上传完整日志或存档。
