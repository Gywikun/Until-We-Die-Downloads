from pathlib import Path
import hashlib, os, subprocess, sys, zipfile, shutil
from launchers import LAUNCHERS,build
ROOT=Path(__file__).resolve().parent
os.chdir(ROOT)
out=ROOT/'build'
out.mkdir(exist_ok=True)
res=out/'res'
build(res)
csc=str(Path(os.environ['SystemRoot'])/'Microsoft.NET/Framework64/v4.0.30319/csc.exe')
dll='UntilWeDie.StoryExpansion.dll'
digest='5639f1646f23888c66b3957b7a37d29ac0e24ddb5a7c063c4cb934a7f94c7ba2'
def sha(b):return hashlib.sha256(b).hexdigest()
if __name__=='__main__':
    with zipfile.ZipFile(sys.argv[1]) as z:
        plugin=z.read('BepInEx/plugins/StoryExpansion/'+dll)
    if sha(plugin)!=digest: raise ValueError("Incorrect 1.2.2 plugin payload")
    installer=(ROOT/'src'/'Installer.cs').read_text(encoding='utf-8-sig')
    if any(item not in installer for item in (
            'PluginHash="'+digest.upper()+'"', 'entry.Length=='+str(len(plugin))+',',
            'ModHash="'+sha(Path(sys.argv[1]).read_bytes()).upper()+'"')):
        raise ValueError("Installer expects a different release archive or DLL")
    helpfile='安装与游玩说明.txt'
    (res/helpfile).write_bytes((ROOT/'src'/helpfile).read_text(encoding='utf-8-sig').replace('\n','\r\n').encode('utf-8-sig'))
    for task,label in [('Install','新玩家安装'),('Update','老玩家更新')]:
        supplied=task=='Install'
        name='UntilWeDie-'+task+'-v1.2.2-win-x64'
        path=out/(task+'.exe')
        args=[csc,'/nologo','/platform:x64','/target:winexe','/optimize+','/codepage:65001','/out:'+str(path),'/r:System.Windows.Forms.dll','/r:System.Drawing.dll','/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll']
        if supplied:args+=['/define:FRESH']
        for i,f in enumerate([*LAUNCHERS,helpfile]):args+=['/res:'+str(res/f)+',file'+str(i)]
        subprocess.run(args+[str(ROOT/'src'/'Installer.cs')],check=True)
        for slim in [False,True]:
            p=out/(name+('-Web' if slim else '')+'.zip')
            guide='《誓死坚守》战役扩展 1.2.2　'+label+'\n\n完整解压到独立空文件夹。退出游戏，双击 '+task+'.exe，确认 Steam 游戏目录后点击按钮。\n'
            guide+=('本包按需从下载仓库获取 1.2.2 插件，支持旁置原玩家 ZIP。' if slim else '本包已经包含校验过的 1.2.2 插件，保留 DLL 与程序在同一文件夹。')
            guide+=('新装时还会按需从 BepInEx 官方下载加载器及首次启动依赖。\n' if supplied else '保留已安装的 BepInEx 6 IL2CPP x64 加载器。\n')
            guide+='\n'+(res/helpfile).read_text(encoding='utf-8-sig')
            with zipfile.ZipFile(p,'w') as z:
                for f,b in [(task+'.exe',path.read_bytes()),('请先阅读.txt',guide.replace('\n','\r\n').encode('utf-8-sig'))]+([] if slim else [(dll,plugin)]):
                    z.writestr(zipfile.ZipInfo(f,(2027,1,2,0,0,0)),b,compress_type=zipfile.ZIP_DEFLATED)
            print(p.name,p.stat().st_size,sha(p.read_bytes()))
