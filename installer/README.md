# 战役扩展安装助手

玩家请使用[下载首页](../README.md)中的两个安装助手之一。遇到问题请先看[安装与排错](../INSTALL.md)。

此目录是 Windows 安装助手的源码和启动脚本测试。它不包含游戏本体、战役插件源码或第三方运行库。程序按需获取已发布的 E 版插件和官方依赖，并核对固定的 SHA-256。老玩家模式不安装加载器。

## 本地构建

在 Windows x64 上准备 Python 3、.NET Framework 4.7.2 或更新版本及 Framework64 的 C# 编译器。下载[原 E 版手动安装包](https://github.com/Gywikun/Until-We-Die-Downloads/releases/download/v1.2.1-E/Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip)到当前目录。打开 PowerShell，执行以下命令。

```powershell
python -B test_launchers.py
python -B build.py .\Winter-Crossing-v1.2.1-E-win-x64-087793C6.zip
```

构建脚本在 `build` 生成安装和更新两组 ZIP。文件名带 `-Web` 的是下载首页使用的在线助手。其余 ZIP 附带通过校验的插件 DLL，均未包含第三方加载器。编译时间等元数据可能影响本地构建的哈希。验证发布包时请使用[安装教程](../INSTALL.md)里的校验值。

## 本次验证范围

- 在 Windows 隔离游戏副本内，使用公开 E 版 ZIP、BepInEx 794 和 Unity 2019.4.26 原包测试安装、重复安装及从 1.1.3 升级。检查插件哈希、四个脚本、旧插件备份、已有加载器和模拟存档。
- 在 Windows 命令行测试中英文代码页、含特殊字符的安装路径、缺失或空文件提示和四个启动参数。测试拒绝损坏的压缩包、重复插件、加载器冲突和禁用的配置。模拟脚本写入失败，检查已改动文件回退。
- 用隔离副本启动游戏，检查选关模式的插件加载、第二关、第三关和母皇演练的启动日志。测试没有登录 Steam，未做在线下载成功、真人选关或整局通关验证。Unity 日志出现 Steam 未初始化和界面材质警告，未阻止这些启动检查。
