<h1 align="center">誓死坚守 · 战役扩展</h1>

<p align="center"><strong>革命广场　·　万足渡河</strong>　｜　非官方 MOD</p>

<p align="center">
  <a href="https://github.com/Gywikun/Until-We-Die-Downloads/releases/download/v1.2.1-E/Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip"><strong>⬇ 下载 v1.2.1-E 狂热者正式版</strong></a><br>
  <sub>Windows x64　·　18.8 MB　·　需自备游戏本体</sub>
</p>

<p align="center">
  <a href="#实机演示">实机视频</a> · <a href="#安装与升级">安装指南</a> · <a href="CHANGELOG.md">更新记录</a> · <a href="#玩家反馈">玩家反馈</a>
</p>

---

<img align="right" width="36%" src="https://github.com/user-attachments/assets/290d348f-2b54-4ce7-9952-85a4c4aff249" alt="狂热者来袭，革命广场第十夜，四名狂热者举斧冲向西墙">

### 狂热者来袭

四名狂热者，几斧破墙？

- **挥斧**　握斧更稳，掉帧时动作不再倒退。
- **眩晕**　进场被击晕时不再突然横移。
- **破墙**　四人收斧、回握的节奏各有不同。

攻击间隔、伤害和存档格式不变。  
已安装 E 版的玩家无需重复下载。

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

首次安装需要《誓死坚守》（Until We Die）Windows x64 原版游戏和 BepInEx 6 IL2CPP x64。

> ⚠️ **游戏本体 · 第三方破解版风险提示**
>
> [byrutgame.org 的《誓死坚守》页面（俄文）](https://byrutgame.org/17594-until-we-die.html) 将 2021.07.01 版标为内置破解补丁的版本。该站文件的安全性及其与本 MOD 的兼容性均未经核验，建议通过官方渠道获取游戏。

1. 首次安装 BepInEx 后，运行一次游戏完成初始化，然后退出。
2. 如已装过旧版，将旧插件、启动脚本和整个 `BepInEx/saves` 目录备份到游戏目录外。请保留原存档，插件目录及其子目录中只留一份 `UntilWeDie.StoryExpansion.dll`。
3. 下载页面顶部的完整 MOD 包，保留文件夹结构，完整解压到 `Until We Die.exe` 所在目录。
4. 双击 `三关选关.bat` 或所需关卡的启动文件。更多操作见包内的 `安装与游玩说明.txt`。

请下载文件名含 `win-x64` 的 ZIP。GitHub 自动生成的 `Source code` 压缩包只含下载站文档，不能用于安装。

<details>
<summary><strong>核对安装包和插件版本</strong>　SHA-256</summary>

正式版沿用原 E 版安装包，包内说明仍写着“公开测试版”。插件管理器显示 `1.2.1`。请核对插件文件 `UntilWeDie.StoryExpansion.dll` 的 SHA-256，E 版以 `087793C6` 开头。

`Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip` 的 SHA-256

```text
D391279045C9D2818530CB6FD47B2B57E676264E9462C5D8E4BE2ECD6E924317
```

</details>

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

遇到问题时，请尽量写明**版本、关卡、难度、第几天或第几夜、当时做了什么、实际发生了什么**。如果是动作问题，附上大致帧率、同屏人数和一段短视频，会更容易复现。

> 可以复制填写　版本 ____ ｜ 关卡与难度 ____ ｜ 天数或夜数 ____ ｜ 触发步骤 ____ ｜ 实际表现 ____ ｜ 建议 ____

请遮住截图和视频中的个人信息。请勿公开上传个人存档或完整日志。
