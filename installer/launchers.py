"""Produce the four E-edition player shortcuts. No game install is needed."""
from pathlib import Path

LAUNCHERS = {
    "三关选关.bat": "--uwd-choose-station",
    "第二关·革命广场.bat": "--uwd-revolution-square",
    "第三关·万足渡河.bat": "--uwd-winter-crossing",
    "驮城母皇·决战演练.bat": "--uwd-winter-queen",
}

# Keep the initial lines ASCII. Delayed expansion would eat "!" in Steam paths.
# All CALL arguments are fixed, relative filenames, never a user-supplied path.
# Keep each UTF-8 message and its GOTO on a single physical line. Some versions
# of CMD lose the next line when a script changes between DBCS and UTF-8.
_SCRIPT = r'''@echo off
setlocal EnableExtensions DisableDelayedExpansion
set "_uwdCP="
for /f "tokens=2 delims=:" %%C in ('chcp') do set "_uwdCP=%%C"
chcp 65001 >nul
pushd "%~dp0" || goto no_dir
call :file "Until We Die.exe" || goto no_game
call :file "winhttp.dll" || goto no_loader
call :file "doorstop_config.ini" || goto no_config
call :file "BepInEx\core\BepInEx.Core.dll" || goto no_core
call :file "BepInEx\core\BepInEx.Unity.IL2CPP.dll" || goto no_il2cpp
call :file "dotnet\coreclr.dll" || goto no_runtime
call :file "BepInEx\plugins\StoryExpansion\UntilWeDie.StoryExpansion.dll" || goto no_plugin
start "" ".\Until We Die.exe" @@FLAG@@
if errorlevel 1 goto launch_failed
popd
if defined _uwdCP chcp %_uwdCP% >nul
exit /b 0

:file
if not exist "%~1" exit /b 1
if "%~z1"=="" exit /b 1
if "%~z1"=="0" exit /b 1
exit /b 0

:no_dir
echo 无法打开启动脚本所在的文件夹。请先完整解压安装包，再从游戏目录运行。 & goto wait

:no_game
echo 未找到有效的 Until We Die.exe，启动脚本可能放错了位置。 & echo 请在 Steam 游戏库右键《誓死坚守》，选择“管理”中的“浏览本地文件”。 & echo 请在该目录安装，确认启动脚本与 Until We Die.exe 在同一个文件夹。 & goto problem

:no_loader
echo 缺少或损坏 winhttp.dll，加载器无法启动。 & echo 只有 BepInEx 文件夹并不代表已装好加载器。 & goto repair

:no_config
echo 缺少或损坏 doorstop_config.ini，加载器配置不完整。 & goto repair

:no_core
echo 缺少或损坏 BepInEx\core\BepInEx.Core.dll，加载器核心不完整。 & goto repair

:no_il2cpp
echo 缺少或损坏 BepInEx\core\BepInEx.Unity.IL2CPP.dll。 & echo 请核对加载器版本。BepInEx 5、Mono 版和 32 位版均不适用。 & goto repair

:no_runtime
echo 缺少或损坏 dotnet\coreclr.dll，加载器运行环境不完整。 & goto repair

:repair
echo 请按新玩家包的安装教程检查 BepInEx 6 Unity.IL2CPP-win-x64 环境。 & echo 请勿单独从第三方网站下载缺失的 DLL。 & goto problem

:no_plugin
echo 游戏目录内缺少有效的战役扩展插件。请核对下列相对路径。 & echo BepInEx\plugins\StoryExpansion\UntilWeDie.StoryExpansion.dll & echo 请使用老玩家更新包补装插件，避免多套一层文件夹。 & goto problem

:launch_failed
echo 未能启动 Until We Die.exe。请先打开 Steam，确认原版游戏可以正常启动。 & echo 如仍有问题，请回帖附上报错截图并遮住个人信息。 & goto problem

:problem
popd
:wait
echo 按任意键关闭窗口。 & pause >nul
if defined _uwdCP chcp %_uwdCP% >nul
exit /b 1
'''


def build(folder: Path) -> None:
    """Write only the four UTF-8, BOM-free CRLF batch files to a staging folder."""
    folder = Path(folder)
    folder.mkdir(parents=True, exist_ok=True)
    for name, flag in LAUNCHERS.items():
        contents = _SCRIPT.replace("@@FLAG@@", flag).replace("\n", "\r\n")
        (folder / name).write_bytes(contents.encode("utf-8"))
