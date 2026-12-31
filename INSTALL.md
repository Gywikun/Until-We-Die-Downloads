<h1 align="center"><sub>《誓死坚守》战役扩展</sub><br>安装与排错</h1>

<p align="center">
  <a href="README.md">下载首页</a> · <a href="#第三步进入-mod">选关</a> · <a href="#交给-ai-处理">AI 指令</a> · <a href="CHANGELOG.md">更新记录</a><br>
  <a href="#下载失败怎么办">下载失败</a> · <a href="#常见中文提示">报错</a> · <a href="#备份与恢复">恢复存档</a> · <a href="#核对-sha-256">校验码</a>
</p>

## 第一步　选一个包

**只需选一个包**（约 20 KB）。助手会联网下载并校验所需文件。

<p align="center">
  <a href="https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip"><img src="assets/install.svg" width="376" alt="下载新玩家一键安装包，首次安装或只能玩原版时选这个"></a>
  <a href="https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip"><img src="assets/update.svg" width="376" alt="下载老玩家更新包，旧版能运行或已装好加载器时选这个"></a>
</p>

- **[新装包](https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip)**　第一次安装，或解压后从未成功进入 MOD。
- **[更新包](https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip)**　旧版 MOD 能运行，或已装好 BepInEx 6 IL2CPP x64。

**只有 `BepInEx` 文件夹？** 可能仍缺少加载器。保留现有文件，用新装包检查。以前能玩、更新后才进原版，请看[启动排查](#安装成功但只能进原版)。

**已装 E 版？** 运行正常就无需重装。如需中文报错脚本，可用更新包。已通过校验的插件不会重复下载。

### 运行前检查

- **环境**　自备 Steam 正版游戏、Windows x64 和 .NET Framework 4.7.2 或更高版本。
- **下载量**　E 版插件约 18.8 MB。新装可能还需下载加载器与 Unity 基础库，合计约 42 MB。
- **来源**　请用上面的下载入口。GitHub 的 `Source code` 和 `Code → Download ZIP` 不能用于安装。

> 助手尚未签名，系统可能显示“未知发布者”。运行前请[核对来源和 SHA-256](#核对-sha-256)，保持系统防护开启。助手无需 Steam 账号或密码。

## 第二步　确认游戏位置

1. **退出游戏**　先确认原版能启动，再退出游戏，保持 Steam 登录。
2. **完整解压**　把选好的 ZIP 解压到独立空文件夹，例如桌面上的“战役扩展安装”。不要在压缩软件里运行，也不用手动覆盖游戏文件。
3. **打开助手**　新装双击 `Install.exe`，更新双击 `Update.exe`。核对助手显示的游戏目录。

### 找不到目录或装了多份游戏

在 Steam 库右键《誓死坚守》，选择 **管理 → 浏览本地文件**。正确的文件夹里能同时看到以下四项。

- `Until We Die.exe`
- `Until We Die_Data`
- `UnityPlayer.dll`
- `GameAssembly.dll`

复制地址栏路径粘贴到助手，或点 **浏览…** 选择这一层。不要再进入 `Until We Die_Data`、`BepInEx` 或 `plugins`。

### 开始安装或更新

- **新装**　点 **开始安装**，助手会按需补齐加载器和启动依赖。
- **更新**　点 **备份并更新**，助手会保留已安装的加载器。

写入期间不要启动游戏，等出现成功提示再关闭助手。[下载失败](#下载失败怎么办) · [查看中文报错](#常见中文提示)

## 第三步　进入 MOD

安装成功后，助手会尝试在游戏目录中选中 **`三关选关.bat`**。双击它，进入游戏设置，点击场景名称切换关卡。首次启动会生成文件，请耐心等待。

也可以直接双击对应脚本。切换脚本前请先退出游戏。

- **第二关 · 革命广场**<br>
  `第二关·革命广场.bat`
- **第三关 · 万足渡河**　从第一天开局<br>
  `第三关·万足渡河.bat`
- **母皇决战演练**　直接练习决战<br>
  `驮城母皇·决战演练.bat`

第二关、第三关和演练分别存档。想保留进度，请勿点击 **重新开始**。直接在 Steam 点“开始游戏”可能沿用上一次原版进度。

[关卡介绍](README.md#选择关卡) · [只能进原版](#安装成功但只能进原版) · [恢复存档](#备份与恢复)

## 下载失败怎么办

> **安装助手 ZIP 要解压，补下载的依赖 ZIP 不要解压。** 只下载报错中缺少的那一项。

**[下载战役扩展 E 版插件](https://github.com/Gywikun/Until-We-Die-Downloads/releases/download/v1.2.1-E/Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip)**<br>
新装或更新时提示战役扩展下载失败。<br>
`Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip`

**[下载 BepInEx 6 加载器](https://builds.bepinex.dev/projects/bepinex_be/794/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794%2B54792c7.zip)**<br>
新装缺少加载器时用。请保留文件名中的 `+`。<br>
`BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794+54792c7.zip`

**[下载 Unity 2019.4.26 基础库](https://unity.bepinex.dev/libraries/2019.4.26.zip)**<br>
仅在新装提示缺少这个版本时使用。其他 Unity 版本由加载器在首次启动时处理。<br>
`2019.4.26.zip`

### 下载后怎么放

1. [核对校验码](#核对-sha-256)，保持上面的英文文件名。若浏览器加了 ` (1)`，先核对再改回原名。
2. 将依赖 ZIP 和解压后的 `Install.exe` 或 `Update.exe` 放在**同一个文件夹**。
3. 重新运行助手。助手会先检查同名本地文件。

**提示 SHA-256 不匹配**　先将出错的 ZIP 移出助手所在文件夹，再从上方对应链接重下。不要从陌生网站单独下载 DLL。

## 常见中文提示

[进了原版](#安装成功但只能进原版) · [游戏目录](#游戏目录与权限) · [加载器](#加载器) · [插件](#战役扩展插件)

### 安装成功但只能进原版

1. 完全退出游戏。在游戏目录中双击<br>
   `第二关·革命广场.bat`。
2. 查看 `BepInEx\LogOutput.log`。先确认生成或修改时间对应这次启动，避免误读旧日志。
3. 搜索这行加载记录。<br>
   `Loading [Until We Die Story Expansion 1.2.1]`

如果没有新日志，先[检查加载器](#加载器)。有新日志但找不到加载记录，再[检查插件](#战役扩展插件)。

**版本显示 1.2.1 或“公开测试版”**　E 版插件日志显示 1.2.1，旧手动包说明里仍有测试版字样。可通过[核对插件文件](#已安装的插件)确认版本。

### 游戏目录与权限

**找不到 Until We Die.exe**<br>
从 Steam 重新[打开游戏目录](#找不到目录或装了多份游戏)，选择能直接看到 EXE 的那一层。

**游戏本体不完整**<br>
退出游戏，打开 Steam 游戏属性，在 **已安装文件** 中验证游戏文件，再确认原版可以启动。

**没有写入权限或文件被占用**<br>
退出游戏和其他安装助手。检查磁盘空间，以及游戏目录、备份目录的写入权限。必要时通过 Steam 移到可写的游戏库。

### 加载器

**缺少 winhttp.dll、doorstop_config.ini、BepInEx 核心或 dotnet**<br>
用[新装包](#第一步选一个包)检查。已有文件与指定加载器冲突时，助手会停止。先备份原环境，再确认是否安装过其他加载器。

**已有加载器停用或指向其他插件**<br>
核对原有加载器配置。需要 BepInEx 6 Unity.IL2CPP win-x64。BepInEx 5、Mono 或 x86 版不适用。

### 战役扩展插件

**缺少战役扩展插件**<br>
在游戏目录中检查以下文件。若加载器已装好，可用[更新包](#第一步选一个包)补装。

`BepInEx\plugins\StoryExpansion\UntilWeDie.StoryExpansion.dll`

**其他位置已有同名插件**<br>
退出游戏，在 `BepInEx\plugins` 及子目录中查找 `UntilWeDie.StoryExpansion.dll`。保留上面路径中的插件，把确认重复的旧副本移到游戏目录外备份，再更新。

<sub>安装助手和四个启动脚本支持中文提示。Windows、Steam、Unity 和 BepInEx 的系统消息及日志可能仍是英文。</sub>

[仍然打不开](#仍然打不开) · [只读排查指令](#安装后打不开或只能玩原版) · [返回选包](#第一步选一个包)

## 备份与恢复

**找到备份**　将下面的路径粘贴到资源管理器地址栏，打开对应安装时间的文件夹。

`%LOCALAPPDATA%\UntilWeDie-StoryExpansion\Backups`

写入前，助手会备份已有的目标插件、同名启动脚本、安装说明和 `BepInEx\saves` 内的文件。复制失败会停止安装。助手不会改写存档，备份范围不含 Steam 云存档或其他 MOD 的独立数据。

### 写入中断或未能全部还原

出现写入错误时，助手会尝试撤销本次写入。若程序被强制关闭或提示未能全部还原，请按以下顺序处理。

1. **保护当前进度**　退出游戏，把当前插件、脚本和存档另行备份到游戏目录外。
2. **恢复原文件**　打开备份里的 `安装清单.txt`，按“替换”项恢复原文件。
3. **核对新增项**　标为“新增”的文件，只有确认其他 MOD 不依赖它们后才移出。
4. **按需恢复存档**　确认存档与要恢复的进度相符，再单独恢复，避免覆盖较新的进度。

## 核对 SHA-256

在下载文件夹中打开 PowerShell，运行下面的命令。按文件名比对**完整的 64 位校验码**。屏幕上的换行不属于校验码。

`Get-FileHash -Algorithm SHA256 -Path *.zip`

### 两个安装助手

**新装包**<br>
`UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip`<br>
`55BD7847EF4694DB1F8DD7F47CA6D0AFA984CB7534600ADFE202C6B417E0CE4D`

**更新包**<br>
`UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip`<br>
`2A25CC0A36BF4D6A4AF286FFE06F2FE38B1170D76D0FAC3E7A82BF11F89F9D9C`

[返回安装步骤](#第二步确认游戏位置) · [重新选包](#第一步选一个包)

### 补下载的 ZIP

**E 版插件原包**<br>
`D391279045C9D2818530CB6FD47B2B57E676264E9462C5D8E4BE2ECD6E924317`

**BepInEx 6 构建 794**<br>
`0DB23E255F957D8C8E1EB5FA4C3A02487B14B9440EB2864ABF30E9EC76CA1F60`

**Unity 2019.4.26 基础库**<br>
`DD6CFB2DB198030CDA1AFC09CA0B3346A7C810B4CF40429F829834C98FF9503F`

[返回依赖下载](#下载失败怎么办) · [查看放置位置](#下载后怎么放)

### 已安装的插件

在游戏目录下的 `BepInEx\plugins\StoryExpansion` 文件夹中打开 PowerShell，单独核对 DLL。

`Get-FileHash -Algorithm SHA256 -Path .\UntilWeDie.StoryExpansion.dll`

**`UntilWeDie.StoryExpansion.dll`**<br>
`087793C6AB9430609647A72CE8D961CE224AFDDB73E1A82EB4769401A46B40F7`

[返回插件排查](#战役扩展插件) · [启动选关](#第三步进入-mod)

## 交给 AI 处理

[首次安装](#首次安装) · [老玩家更新](#老玩家更新) · [只读排查](#安装后打不开或只能玩原版)

选一段，点代码框右上角的复制按钮，粘贴到能访问本机文件的 Codex 等 AI 助手对话框。**不要粘贴到 PowerShell 或命令提示符。**

助手使用图形界面，没有静默安装参数。AI 无法操作窗口时，可按提示手动点击。若 AI 找不到教程，请附上[本页链接](https://github.com/Gywikun/Until-We-Die-Downloads/blob/main/INSTALL.md)。普通聊天助手也可以根据打码截图指导排查。

### 首次安装

适合第一次安装或只解压过手动包的玩家。

```text
请帮我在 Windows 上
首次安装《誓死坚守》
Steam 版战役扩展。
请先读 GitHub 教程。
仓库所有者 Gywikun
仓库名
Until-We-Die-Downloads
main 分支 INSTALL.md

用 Steam 定位游戏目录，
核实 Until We Die.exe
和 Until We Die_Data。
等我保存退出后再操作。
多份游戏或冲突先问我。
检查现有加载器和插件，
能正常玩就不必重装。

只用教程内的新装包。
先校验 SHA-256，
再解压到独立空目录。
打开 Install.exe，
核对路径，点开始安装。
仅按教程补下载依赖。
校验后保留原名，勿解压，
放在安装助手旁重试。
校验不符立即停止。
保留存档和其他 MOD，
不关系统防护，不开新局。

核对插件哈希和四个脚本，
告诉我如何选关。
不能操作时请指导点击，
未实测的步骤请说明。
```

### 老玩家更新

适合之前已经能正常进入 MOD 的玩家。

```text
请将 Steam 版
《誓死坚守》战役扩展
更新到最新正式版。
请先读 GitHub 教程。
仓库所有者 Gywikun
仓库名
Until-We-Die-Downloads
main 分支 INSTALL.md

用 Steam 定位游戏目录。
确认游戏已退出，勿强退。
检查加载器、插件和脚本。
最新版且中文脚本齐全
就无需重装。
如有多份游戏、重复插件、
开发版或加载器异常，
请停止操作，先问我。

只用教程里的更新包。
核对 SHA-256 后
再解压到独立空目录。
校验不符立即停止。
打开 Update.exe，
核对路径，点备份并更新。
保留加载器和其他 MOD。
保留所有存档，不要读档
或重新开始。

核对清单和四个启动脚本，
检查插件哈希，确认
旧插件和存档已有备份。
请用中文报告版本、
备份位置和验证结果。
无法操作时请指导点击，
说明哪些步骤还没完成。
```

### 安装后打不开或只能玩原版

这段指令只检查原因。可在末尾补充报错文字，或附一张打码截图。

```text
请只读排查 Steam 版
《誓死坚守》战役扩展
打不开或只能玩原版。
请先读 GitHub 教程。
仓库所有者 Gywikun
仓库名
Until-We-Die-Downloads
main 分支 INSTALL.md

核对 Steam 游戏目录
和解压层级，检查脚本与
Until We Die.exe
是否在同一文件夹。
核对 winhttp.dll 和
doorstop_config.ini
的启用状态及目标。
检查 BepInEx 6
IL2CPP x64 核心及
dotnet\coreclr.dll。
查插件路径、哈希和副本。

查看 BepInEx 下的
LogOutput.log 时间、
本次加载记录和报错。
日志缺失或已过期时，
请说明证据不足。

勿删文件、运行安装器、
改存档或关闭系统防护。
仅摘录打码后的错误行，
不要上传完整日志。
用中文报告证据和原因，
给出最小修复步骤。
先说明影响和备份办法，
等我确认再做任何改动。
```

## 仍然打不开

请在[玩家反馈](README.md#玩家反馈)或原视频评论区说明以下情况。

- 用的是新装包还是更新包，原版能否正常启动。
- 卡在哪一步，窗口显示了什么报错。
- 可附打码后的报错窗口、游戏目录截图或错误附近几行日志。

**请遮住用户名和个人路径，勿公开上传完整日志或存档。**

[返回下载首页](README.md) · [重新选包](#第一步选一个包) · [常见报错](#常见中文提示)
