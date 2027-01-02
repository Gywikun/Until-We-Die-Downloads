"""Run with python -B test_launchers.py on Windows. Only a temporary mock runs."""
from pathlib import Path
from tempfile import TemporaryDirectory
import os
import subprocess
import time
import unittest

from launchers import LAUNCHERS, build


EXPECTED = {
    "三关选关.bat": "--uwd-choose-station",
    "第二关·革命广场.bat": "--uwd-revolution-square",
    "第三关·万足渡河.bat": "--uwd-winter-crossing",
    "驮城母皇·决战演练.bat": "--uwd-winter-queen",
}
GAME = "Until We Die.exe"
FILES = [
    "winhttp.dll", "doorstop_config.ini",
    r"BepInEx\core\BepInEx.Core.dll", r"BepInEx\core\BepInEx.Unity.IL2CPP.dll",
    r"dotnet\coreclr.dll", r"BepInEx\plugins\StoryExpansion\UntilWeDie.StoryExpansion.dll",
]


class LauncherTests(unittest.TestCase):
    def setUp(self):
        tmp = TemporaryDirectory(prefix="uwd-shortcuts-")
        self.addCleanup(tmp.cleanup)
        self.base = Path(tmp.name)
        self.root = self.base / "游戏库 !abc! & (Steam) 100%" / "Until We Die"
        build(self.root)

    def test_structure(self):
        self.assertEqual(LAUNCHERS, EXPECTED)
        self.assertEqual({p.name for p in self.root.iterdir()}, set(EXPECTED))
        for name, flag in EXPECTED.items():
            raw = (self.root / name).read_bytes()
            self.assertTrue(raw.startswith(b"@echo off\r\n"))
            self.assertNotIn(b"\n", raw.replace(b"\r\n", b""))
            script = raw.decode("utf-8")
            self.assertIn("chcp 65001", script)
            self.assertEqual(script.count("--uwd-"), 1)
            self.assertIn('start "" ".\\Until We Die.exe" ' + flag, script)
            self.assertNotIn("saves", script.lower())

    def run_bat(self, name, cp=936, success=False):
        env = dict(os.environ, abc="must-not-expand", UWD_TEST_SCRIPT=str(self.root / name))
        # Exercise paths containing spaces, ampersands and literal exclamation marks.
        result = subprocess.run(
            f'"{os.environ["ComSpec"]}" /d /v:off /c chcp {cp} >nul & "%UWD_TEST_SCRIPT%"',
            input=b"\r\n", cwd=self.base, env=env, timeout=12,
            stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
        )
        output = result.stdout.decode("utf-8", "replace")
        self.assertEqual(result.returncode, 0 if success else 1, output)
        self.assertNotIn("\ufffd", output)
        self.assertNotIn("not recognized", output)
        if not success:
            self.assertIn("按任意键关闭窗口", output)
        return output

    @unittest.skipUnless(os.name == "nt", "Windows CMD required")
    def test_missing_incomplete_and_empty(self):
        name = "三关选关.bat"
        for file in [GAME] + FILES:
            target = self.root / file
            target.parent.mkdir(parents=True, exist_ok=True)
            for shortcut in EXPECTED:
                for cp in (936, 437):
                    with self.subTest(shortcut=shortcut, cp=cp, missing=file):
                        self.assertIn(file, self.run_bat(shortcut, cp))
            target.touch()
            self.assertIn(file, self.run_bat(name))
            target.write_bytes(b"placeholder")
        # A misnested DLL must not be treated as correctly installed.
        plugin = self.root / FILES[-1]
        plugin.rename(plugin.parent / "moved.dll")
        plugin.mkdir()
        self.assertIn(FILES[-1], self.run_bat(name))
        plugin.rmdir()
        plugin.write_bytes(b"mock")
        # Simulate START setting a nonzero status; never launch the placeholder.
        bat = self.root / name
        text = bat.read_bytes()
        launch = b'start "" ".\\Until We Die.exe" --uwd-choose-station'
        self.assertIn(launch, text)
        bat.write_bytes(text.replace(launch, b'"%ComSpec%" /d /c exit /b 41'))
        self.assertIn("未能启动", self.run_bat(name))

    @unittest.skipUnless(os.name == "nt", "Windows CMD required")
    def test_mock_game(self):
        for file in FILES:
            path = self.root / file
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(b"mock")
        sentinel = self.root / "BepInEx/saves/mock.data"
        sentinel.parent.mkdir()
        sentinel.write_bytes(b"sentinel")
        capture = self.root / "capture.txt"
        compiler = Path(os.environ["SystemRoot"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
        code = self.base / "mock.cs"
        code.write_text(
            'using System;using System.IO;class Mock { static void Main(string[] args){'
            'File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"capture.txt"),'
            'Environment.CurrentDirectory+"\\n"+String.Join(" ",args));}}', encoding="ascii")
        subprocess.run([compiler, "/nologo", "/target:winexe", "/out:"+str(self.root / GAME),
                        str(code)], cwd=self.base, check=True, timeout=15)
        for i, (name, flag) in enumerate(EXPECTED.items()):
            self.run_bat(name, 437 if i % 2 else 936, success=True)
            for _ in range(100):
                if capture.exists() and capture.stat().st_size:
                    break
                time.sleep(.05)
            # CMD can expand an 8.3 TEMP alias before starting the game.
            directory, argument = capture.read_text(encoding="utf-8-sig").split("\n")
            self.assertTrue(self.root.samefile(directory), directory)
            self.assertEqual(argument, flag)
            capture.unlink()
            self.assertEqual(sentinel.read_bytes(), b"sentinel")
        self.assertEqual(set(sentinel.parent.iterdir()), {sentinel})


if __name__ == "__main__":
    unittest.main(verbosity=2)
