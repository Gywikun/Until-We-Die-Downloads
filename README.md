<h1 align="center">誓死坚守 · 战役扩展</h1>

<p align="center"><strong>革命广场　·　万足渡河</strong>　｜　非官方 MOD</p>

<p align="center">
  <a href="https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip"><strong>⬇ 新玩家一键安装包</strong></a>　·　<a href="https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip"><strong>⬇ 老玩家更新包</strong></a><br>
  <sub>v1.2.1-E 狂热者正式版　·　Windows x64　·　在线安装助手　·　需自备游戏本体</sub>
</p>

**第一次装，或之前解压后只能玩原版？** 选“新玩家一键安装包”。两个包只要下一个，每个约 20 KB。解压后运行安装助手，它会按需下载并校验文件。

<details>
<summary><strong>不确定该下哪个包？展开复制给 AI 的安装指令</strong></summary>

将下面整段复制到能访问本机文件的 Codex 等 AI 助手对话框。请勿在命令行执行。

```text
请帮我在 Windows 上安装或修复 Steam 版《誓死坚守》战役扩展。
先读 https://github.com/Gywikun/Until-We-Die-Downloads/blob/main/INSTALL.md
定位游戏目录，等我退出游戏后再操作。缺少加载器用新玩家包，加载器完整用老玩家更新包。已是最新版且运行正常就不用重装。
只用教程列出的下载来源，核对 SHA-256 后再运行图形助手。保留存档和其他 MOD，遇到冲突或多份游戏先停下确认。不要强退游戏或开新局。
完成后核对插件、启动脚本和备份，告诉我如何选关。无法操作窗口时告诉我该点哪里，未实测的步骤请明确说明。
```

[分别查看首次安装、老玩家更新和只读排查指令](INSTALL.md#交给-ai-处理)

</details>

<p align="center">
  <a href="#实机演示">实机视频</a> · <a href="INSTALL.md">详细安装与排错</a> · <a href="INSTALL.md#交给-ai-处理">复制 AI 指令</a> · <a href="CHANGELOG.md">更新记录</a> · <a href="#玩家反馈">玩家反馈</a>
</p>

---

<img align="right" width="36%" src="https://github.com/user-attachments/assets/290d348f-2b54-4ce7-9952-85a4c4aff249" alt="狂热者来袭，革命广场第十夜，四名狂热者举斧冲向西墙">

### 狂热者来袭

四名狂热者，几斧破墙？

- **挥斧**　握斧更稳，掉帧时动作不再倒退。
- **眩晕**　进场被击晕时不再突然横移。
- **破墙**　四人收斧、回握的节奏各有不同。

攻击间隔、伤害和存档格式不变。  
已装 E 版且能正常游玩，可继续使用。想换成中文报错启动脚本，可运行更新包。

<br clear="both">

## 实机演示

**革命广场 · 第十夜**　｜　6.9 秒

https://github.com/user-attachments/assets/ca8d1f89-a01d-45ca-b42a-e19cddf72510

<sub>耐久条按实录显示，脚步和劈砍声为后期拟音。</sub>

### 从举斧到倒地

![狂热者握斧、举斧、下劈和倒地的八个动作姿势](https://github.com/user-attachments/assets/502f02d2-7d20-4062-b09f-c8a15a82c55d)

多人贴墙前仍可能短暂重叠，严重掉帧时可能跳过部分动作。

<details>
<summary><strong>查看两关的其他改进</strong>　攻城、救援与水路</summary>


| 关卡 | 玩家能看到的变化 |
| --- | --- |
| 革命广场 · 多人攻城 | 修复低帧率下半血的狂热者冲过攻击位置、与同伴挤在同一点的问题。断桥未修时，绕回西线的狂热者会寻找空位。 |
| 革命广场 · 挥斧动作 | 连续劈砍会交替从腰侧和肩上回斧。修复破墙后画面闪回上一斧的问题，眩晕、倒地时动作衔接更自然。 |
| 革命广场 · 救援与存档 | 减少因敌人延迟进场或平民短暂失联导致的撤离误判。保留最近两代清晨存档，文件短暂被占用时会重试保存。 |
| 万足渡河 · 水路与母皇 | 井旁和红阀旁同步显示剩余水量。分水灯指示水流方向，浮排拦巢、弹射体被打断和母皇循水都有更清楚的动作。 |

[查看各项修复细节](CHANGELOG.md)

</details>

## 安装与升级

| 你的情况 | 下载一个即可 | 解压后运行 |
| --- | --- | --- |
| Steam 原版、首次安装、只有 BepInEx 文件夹或缺少加载器 | [新玩家一键安装包](https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip) | `Install.exe` → 开始安装 |
| 旧版 MOD 已能运行，或已装好 BepInEx 6 IL2CPP x64 | [老玩家更新包](https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip) | `Update.exe` → 备份并更新 |

1. 退出游戏，保持 Steam 登录。将所选 ZIP **完整解压到独立空文件夹**。不要在压缩软件里直接运行，也不用把文件拖进游戏目录。
2. 双击对应程序，核对路径。没有自动找到时，在 Steam 库右键《誓死坚守》，选 **管理 → 浏览本地文件**，选中能看到 `Until We Die.exe` 的文件夹。
3. 点击安装或更新。成功后，在游戏目录双击 **`三关选关.bat`**，进入游戏设置，点击场景名称切换关卡。首次启动生成文件需要一些时间。

新装助手可按需下载加载器和首次启动依赖。更新助手保留已安装的加载器。两者都会先备份将替换的文件和已有的 `BepInEx\saves` 存档。如果遇到冲突，请按中文提示操作，先不要删除原文件。

**[下载失败、校验码和存档恢复](INSTALL.md)** · [保留的 E 版手动安装包](https://github.com/Gywikun/Until-We-Die-Downloads/releases/download/v1.2.1-E/Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip)（需自备加载器）· [安装助手源码](installer/)

安装程序尚未进行代码签名。请通过本页核对下载来源与 SHA-256，保留系统防护。请使用合法的原版游戏，第三方修改版的安全性和兼容性未经验证。GitHub 的 `Source code` 和 `Code → Download ZIP` 均不适用于安装。

### 选择关卡

第二关、第三关和母皇演练的进度分别保存。

| 启动文件 | 进入内容 |
| --- | --- |
| `三关选关.bat` | 在游戏设置中切换场景 |
| `第二关·革命广场.bat` | 守住十一夜，修桥并护送平民撤离 |
| `第三关·万足渡河.bat` | 守住九夜，调度水路，迎战驮城母皇 |
| `驮城母皇·决战演练.bat` | 直接练习决战，进度独立保存 |

## 玩家反馈

登录 GitHub 后，可在 [玩家留言页](https://github.com/Gywikun/Until-We-Die-Downloads/commit/57a00e0bdc34305ccc154713f2f3fbd20511573a) 下方留言，也可以在你看到这个 MOD 的原帖下回复。欢迎分享通关体验，尤其想知道哪一夜压力最大、哪里看不懂提示，或者哪只怪物的动作让你觉得奇怪。

安装问题请注明使用的是新装包还是更新包、卡在哪一步，以及中文报错内容。可附带打码的游戏目录截图和 `BepInEx\LogOutput.log` 中相关的错误行。

游玩问题请尽量写明**版本、关卡、难度、第几天或第几夜、当时做了什么、实际发生了什么**。如果是动作问题，附上大致帧率、同屏人数和一段短视频，会更容易复现。

> 可以复制填写　版本 ____ ｜ 关卡与难度 ____ ｜ 天数或夜数 ____ ｜ 触发步骤 ____ ｜ 实际表现 ____ ｜ 建议 ____

请遮住截图和视频中的个人信息。请勿公开上传个人存档或完整日志。
