<div align="center">
  <h1>誓死坚守 · 战役扩展</h1>
  <p><strong>革命广场 · 万足渡河</strong></p>
  <p><sub>非官方 MOD · v1.2.1-E 狂热者正式版 · Windows x64 · Steam</sub></p>
  <p>
    <a href="https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip"><strong>新玩家安装包</strong></a> · <a href="https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip"><strong>老玩家更新包</strong></a> · <a href="https://gywikun.github.io/Until-We-Die-Downloads/"><strong>网页下载站 ↗</strong></a>
  </p>
  <p>
    <sub><a href="#安装与升级">步骤</a> · <a href="#选择关卡">选关</a> · <a href="#实机演示">视频</a> · <a href="INSTALL.md">教程</a> · <a href="CHANGELOG.md">更新</a> · <a href="#玩家反馈">反馈</a></sub>
  </p>
</div>

---

## 安装与升级

**只需下载一个包**（约 20 KB）。需自备 Steam 正版游戏和 Windows x64 系统。

- **[新玩家一键安装包](https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Install-v1.2.1-E-win-x64-Web.zip)**　首次安装、缺少加载器，或只有 `BepInEx` 文件夹。
- **[老玩家更新包](https://github.com/Gywikun/Until-We-Die-Downloads/raw/refs/heads/main/packages/v1.2.1-E/UntilWeDie-Update-v1.2.1-E-win-x64-Web.zip)**　旧版 MOD 能运行，或已装好 BepInEx 6 IL2CPP x64。

E 版运行正常就无需重装；想换用带中文报错提示的启动脚本，可用更新包。

<!-- 后续调整首页排版时，请保留此俄文链接和风险提示，始终直接显示。 -->

> [!WARNING]
> **第三方破解版风险提示** · [byrutgame.org · 俄文页面](https://byrutgame.org/17594-until-we-die.html)
>
> 该站曾标注《誓死坚守》2021.07.01 版内置破解补丁。该站文件的安全性及其与本 MOD 的兼容性均未经核验，建议通过官方渠道获取游戏。

**[AI 指令](INSTALL.md#交给-ai-处理)**　[新装](INSTALL.md#首次安装) · [更新](INSTALL.md#老玩家更新) · [只读排查](INSTALL.md#安装后打不开或只能玩原版)

<details>
<summary><strong>展开复制通用 AI 安装与修复指令</strong></summary>

将下面整段复制到能访问本机文件的 Codex 等 AI 助手对话框。请勿在命令行执行。需要时可附上[安装教程](https://github.com/Gywikun/Until-We-Die-Downloads/blob/main/INSTALL.md)链接。

```text
请安装或修复 Steam 版
《誓死坚守》战役扩展。
请先读 GitHub 教程。
仓库所有者 Gywikun
仓库名
Until-We-Die-Downloads
main 分支 INSTALL.md

用 Steam 定位游戏目录，
等我退出后再操作。
多份游戏或冲突先问我。
缺加载器用新装包，
加载器完整用更新包。
已是最新版且运行正常
就不用重装。

只用教程内的下载来源，
核对 SHA-256 后
再运行安装助手。
保留存档和其他 MOD。
不要强退游戏或开新局。
核对插件、脚本和备份，
告诉我如何选关。
不能操作时请指导点击，
未实测的步骤请说明。
```

</details>

### 安装步骤

> [!NOTE]
> 助手尚未签名，系统可能提示“未知发布者”。运行前请[核对来源和 SHA-256](INSTALL.md#核对-sha-256)，保持系统防护开启。

1. **解压**　退出游戏，保持 Steam 登录。将 ZIP **完整解压到独立空文件夹**，别在压缩包里运行。
2. **运行**　新装双击 `Install.exe`，更新双击 `Update.exe`。助手会联网下载并校验所需文件。
3. **安装**　选中 `Until We Die.exe` 所在的文件夹。新装点 **开始安装**，更新点 **备份并更新**。
4. **启动**　双击 **`三关选关.bat`**。安装成功后可在游戏目录找到它。首次启动需要一些时间。

> [!TIP]
> **找不到目录？** 在 Steam 库右键《誓死坚守》，选 **管理 → 浏览本地文件**，把地址栏路径粘贴到助手即可，无需手动复制文件。
>
> **备份与冲突**　新装会按需补齐加载器，更新会保留已有加载器。两种助手都会先备份将替换的文件和 `BepInEx\saves` 里的存档。遇到冲突请按提示处理，先不要删除原文件。

**[安装与排错](INSTALL.md)** · [下载失败](INSTALL.md#下载失败怎么办) · [常见报错](INSTALL.md#常见中文提示) · [备份与存档](INSTALL.md#备份与恢复) · [手动安装包](https://github.com/Gywikun/Until-We-Die-Downloads/releases/download/v1.2.1-E/Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip)（自备加载器） · [源码](installer/)

<sub>GitHub 的 Source code 和 Code → Download ZIP 不能用于安装。第三方修改版游戏的安全性和兼容性未经验证。</sub>

---

### 选择关卡

用 **`三关选关.bat`** 启动，在游戏设置中点击场景名称即可选关。第二关、第三关和母皇演练分别存档；也可以先退出游戏，再双击对应的启动脚本。

- **革命广场**　守十一夜，修桥护送平民撤离<br>
  `第二关·革命广场.bat`
- **万足渡河**　守九夜，调度水路迎战驮城母皇<br>
  `第三关·万足渡河.bat`
- **母皇演练**　直接练习决战<br>
  `驮城母皇·决战演练.bat`

---

## 实机演示

**革命广场第十夜**，四名狂热者几斧破墙？

https://github.com/user-attachments/assets/ca8d1f89-a01d-45ca-b42a-e19cddf72510

<sub>实录 6.9 秒。耐久条为实机画面，脚步和劈砍声为后期拟音。</sub>

### 狂热者来袭

- **挥斧**　握斧更稳，掉帧时动作不再倒退。
- **眩晕**　进场被击晕时不再突然横移。
- **破墙**　四人收斧、回握的节奏各有不同。

攻击间隔、伤害和存档格式不变。

### 从举斧到倒地

![狂热者握斧、举斧、下劈和倒地的八个动作姿势](https://github.com/user-attachments/assets/502f02d2-7d20-4062-b09f-c8a15a82c55d)

<sub>多人贴墙前仍可能短暂重叠，严重掉帧时可能跳过部分动作。</sub>

<details>
<summary><strong>查看封面与两关的其他改进</strong></summary>

<p align="center">
  <img width="340" src="https://github.com/user-attachments/assets/290d348f-2b54-4ce7-9952-85a4c4aff249" alt="狂热者来袭，革命广场第十夜，四名狂热者举斧冲向西墙">
</p>

- **革命广场 · 多人攻城**　修复低帧率下半血的狂热者冲过攻击位置、与同伴挤在同一点的问题。断桥未修时，绕回西线的狂热者会寻找空位。
- **革命广场 · 挥斧动作**　连续劈砍会交替从腰侧和肩上回斧。修复破墙后画面闪回上一斧的问题，眩晕、倒地时动作衔接更自然。
- **革命广场 · 救援与存档**　减少因敌人延迟进场或平民短暂失联导致的撤离误判。保留最近两代清晨存档，文件短暂被占用时会重试保存。
- **万足渡河 · 水路与母皇**　井旁和红阀旁同步显示剩余水量。分水灯指示水流方向，浮排拦巢、弹射体被打断和母皇循水都有更清楚的动作。

</details>

[查看完整更新记录](CHANGELOG.md) · [返回安装与升级](#安装与升级)

---

## 玩家反馈

登录 GitHub 后，可在[玩家留言页](https://github.com/Gywikun/Until-We-Die-Downloads/commit/57a00e0bdc34305ccc154713f2f3fbd20511573a)下方留言，也可以直接回复原帖。欢迎告诉我们哪一夜最难、哪条提示看不懂，或哪只怪物的动作不自然。

- **安装问题**　请写明新装包或更新包、卡在哪一步、中文报错内容。可附游戏目录截图和 `BepInEx\LogOutput.log` 中相关的错误行。
- **游玩问题**　请写明版本、关卡、难度、天数或夜数、操作和实际表现。反馈动作问题时，附上大致帧率、同屏人数和短视频会更容易复现。

> [!CAUTION]
> **请遮住截图和视频中的个人信息，勿公开上传个人存档或完整日志。**

<details>
<summary><strong>展开复制反馈模板</strong></summary>

```text
版本：
关卡与难度：
第几天或第几夜：
操作步骤：
实际表现：
建议：
```

</details>
