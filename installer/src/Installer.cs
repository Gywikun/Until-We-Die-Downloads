// Windows x64 / .NET Framework 4.7.2+
// No elevation, no PowerShell or registry writes. Files are staged before applying.
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Drawing;
using System.Threading;
using Microsoft.Win32;
using F = System.IO.File;
using D = System.IO.Directory;
using P = System.IO.Path;
[assembly:AssemblyVersion("1.2.3.0")]
[assembly:AssemblyTitle("Until We Die · 战役扩展 1.2.3 版安装助手")]
[assembly:AssemblyProduct("Until We Die Story Expansion")]
public sealed class Installer {
#if FRESH
    public static readonly bool Fresh=true;
#else
    public static readonly bool Fresh=false;
#endif
    public const string Exe="Until We Die.exe", Plugin="UntilWeDie.StoryExpansion.dll";
    public const string PluginPath=@"BepInEx\plugins\StoryExpansion\"+Plugin;
    public const string PluginHash="000E574D2C4728B8F396BEDC2A420E83E36D7AA267C60AB4C11FCF3AA95699E8";
    const string Ldr="BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794+54792c7.zip";
    const string LdrHash="0DB23E255F957D8C8E1EB5FA4C3A02487B14B9440EB2864ABF30E9EC76CA1F60";
    const string Lib="2019.4.26.zip";
    const string LibHash="DD6CFB2DB198030CDA1AFC09CA0B3346A7C810B4CF40429F829834C98FF9503F";
    const string Mod="Winter-Crossing-v1.2.3-win-x64-000E574D.zip";
    const string ModHash="70990AEDBAD0B97C56D8E1864A979A065B5F01A4ACFAA4B4961C6349FDBFB238";
    const string Release="https://github.com/Gywikun/Until-We-Die-Downloads/releases/download/v1.2.3/";
    public static readonly string[] Files={"三关选关.bat","第二关·革命广场.bat","第三关·万足渡河.bat","驮城母皇·决战演练.bat","安装与游玩说明.txt"};
    static readonly string[] Required={@"winhttp.dll","doorstop_config.ini",@"BepInEx\core\BepInEx.Core.dll",@"BepInEx\core\BepInEx.Unity.IL2CPP.dll",@"dotnet\coreclr.dll",
        @"BepInEx\core\BepInEx.Preloader.Core.dll",@"BepInEx\core\BepInEx.Unity.Common.dll",@"BepInEx\core\Il2CppInterop.Runtime.dll",@"BepInEx\core\0Harmony.dll"};
    readonly string root,source,backupBase;
    readonly Action<string> say;
    readonly List<string> plan=new List<string>();
    readonly List<string> applied=new List<string>();
    readonly List<string> created=new List<string>();
    string temp,stage,backup;
    static readonly StringComparison CI=StringComparison.OrdinalIgnoreCase;
    public Installer(string target,string from,string backups,Action<string> status){
        root=P.GetFullPath(target).TrimEnd('\\');source=P.GetFullPath(from);backupBase=P.GetFullPath(backups);say=status;
    }
    static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);}
    static string Sha(string file){
        using(var s=F.OpenRead(file))using(var hash=SHA256.Create())
            return BitConverter.ToString(hash.ComputeHash(s)).Replace("-","");
    }
    static bool Same(string file,string digest){return F.Exists(file)&&Sha(file)==digest;}
    static void Guard(string p){
        if((F.Exists(p)||D.Exists(p))&&(F.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)
            throw new InvalidOperationException("检测到链接目录或文件，请使用真实安装路径以免误写。"+p);
    }
    static string Child(string folder,string rel){
        string path=P.GetFullPath(P.Combine(folder,rel));
        Check(!P.IsPathRooted(rel)&&!rel.Contains(":")&&path.StartsWith(folder.TrimEnd('\\')+"\\",CI),"文件路径不在指定目录内。");
        Guard(folder);
        for(string i=path;i!=null&&i.Length>folder.Length;i=P.GetDirectoryName(i))Guard(i);
        return path;
    }
    string Game(string path){return Child(root,path);}
    static IEnumerable<string> Tree(string dir){
        Guard(dir);
        if(!D.Exists(dir))yield break;
        foreach(var path in D.EnumerateFileSystemEntries(dir)){
            Guard(path);
            if(D.Exists(path)){foreach(var f in Tree(path))yield return f;}
            else yield return path;
        }
    }
    static void Parent(string path){D.CreateDirectory(P.GetDirectoryName(path));}
    static void X64(string file){
        string error="文件不是有效的 Windows x64 组件，请检查版本和文件完整性。"+P.GetFileName(file);
        using(var s=new BinaryReader(F.OpenRead(file))){
            Check(s.BaseStream.Length>128&&s.ReadUInt16()==0x5a4d,error);
            s.BaseStream.Position=60;uint pe=s.ReadUInt32();
            Check(pe+6L<=s.BaseStream.Length,error);
            s.BaseStream.Position=pe;Check(s.ReadUInt32()==0x4550&&s.ReadUInt16()==0x8664,error);
        }
    }
    void Stopped(){
        foreach(var p in Process.GetProcessesByName("Until We Die")){
            using(p){
                if(p.HasExited)continue;
                string path;
                try{path=p.MainModule.FileName;}
                catch{if(p.HasExited)continue;throw new InvalidOperationException("无法确认游戏进程位置，请退出游戏后重试。");}
                Check(!path.Equals(Game(Exe),CI),"请先退出当前目录的《誓死坚守》，再重试。无需关闭 Steam。");
            }
        }
    }
    bool Validate(){
        say("正在核对游戏目录、加载器和旧插件…");
        Check(Environment.Is64BitOperatingSystem,"仅支持 Windows 64 位系统。");
        Check(D.Exists(root)&&root.Length>3&&F.Exists(Game(Exe)),"找不到 Until We Die.exe。请在 Steam 里右键游戏，点“管理 → 浏览本地文件”，选择打开的这一层目录。");
        foreach(string f in new[]{"UnityPlayer.dll","GameAssembly.dll",@"Until We Die_Data\il2cpp_data\Metadata\global-metadata.dat"})
            Check(F.Exists(Game(f)),"游戏本体不完整，缺少 "+f+"。请先在 Steam 验证游戏文件。");
        X64(Game(Exe));X64(Game("GameAssembly.dll"));Stopped();
        Check(!backupBase.StartsWith(root+"\\",CI)&&!backupBase.Equals(root,CI),"备份位置必须位于游戏目录外。");
        string dest=Game(PluginPath);
        foreach(var f in Tree(Game(@"BepInEx\plugins"))){
            if(P.GetFileName(f).Equals(Plugin,CI)&&!f.Equals(dest,CI))
                throw new InvalidOperationException("其他位置已有同名插件。请先将该文件备份到游戏目录外，再重试。\r\n"+f);
        }
        bool found=Required.Any(x=>F.Exists(Game(x)))||D.Exists(Game(@"BepInEx\core"));
        if(!found){
            Check(Fresh,"没有检测到 BepInEx 加载器。请先用新玩家包 Install.exe，只有 BepInEx 文件夹还不够。");
            return true;
        }
        string missing=Required.FirstOrDefault(x=>!F.Exists(Game(x))||new FileInfo(Game(x)).Length==0);
        if(missing!=null&&!Fresh)throw new InvalidOperationException("加载器不完整，缺少 "+missing+"。请用新玩家包 Install.exe 检查，更新包不会覆盖加载器。");
        if(missing!=null)return true;
        X64(Game(Required[0]));X64(Game(Required[4]));
        var core=AssemblyName.GetAssemblyName(Game(Required[2]));
        var il=AssemblyName.GetAssemblyName(Game(Required[3]));
        Check(core.Name=="BepInEx.Core"&&core.Version.Major==6&&il.Name=="BepInEx.Unity.IL2CPP","加载器不匹配，需要 BepInEx 6 Unity.IL2CPP win-x64，不能使用 Mono 或 x86。");
        string cfg=F.ReadAllText(Game("doorstop_config.ini"));
        Check(Regex.IsMatch(cfg,@"(?im)^\s*enabled\s*=\s*true\s*(?:[#;].*)?$")&&
              Regex.IsMatch(cfg,@"(?im)^\s*target_assembly\s*=\s*(?:\.[\\/])?BepInEx[\\/]core[\\/]BepInEx\.Unity\.IL2CPP\.dll\s*(?:[#;].*)?$"),
              "检测到已有加载器被停用或指向其他插件。请先核对 doorstop_config.ini，未替换原配置。");
        return false;
    }
    string Obtain(string name,string hash,string url,string label){
        string local=P.Combine(source,name);
        string path=F.Exists(local)?local:P.Combine(temp,name);
        if(!F.Exists(local)){
            say("正在下载"+label+"…");
            try{
                ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
                var req=(HttpWebRequest)WebRequest.Create(url);
                req.Timeout=60000;req.ReadWriteTimeout=60000;req.UserAgent="UWD-StoryExpansion-Setup/1.2.3";
                using(var response=(HttpWebResponse)req.GetResponse())
                using(var input=response.GetResponseStream())
                using(var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write)){
                    Check(response.ResponseUri.Scheme=="https","下载链接异常。");
                    byte[] b=new byte[131072];int n;
                    while((n=input.Read(b,0,b.Length))>0){
                        Check(output.Length+n<=67108864,"下载大小异常。");output.Write(b,0,n);
                    }
                }
            }catch(WebException){
                throw new InvalidOperationException(label+" 下载失败。请检查网络，或使用包内说明中的链接下载下列文件，原样放到安装程序旁再试。\r\n"+name);
            }
        }
        say("正在核对 "+name+" …");
        Check(Same(path,hash),label+" 的 SHA-256 不匹配，已停止。请核对下载来源，移走损坏的压缩包后重新下载。\r\n"+name);
        return path;
    }
    string Add(string name){
        Check(!plan.Contains(name,StringComparer.OrdinalIgnoreCase),"压缩包出现重复路径。");
        string dest=Game(name);Check(!D.Exists(dest),"文件位置被同名文件夹占用。"+dest);
        string output=Child(stage,name);Parent(output);plan.Add(name);return output;
    }
    void ProvideLoader(){
        var zip=Obtain(Ldr,LdrHash,"https://builds.bepinex.dev/projects/bepinex_be/794/"+Uri.EscapeDataString(Ldr),"BepInEx 6 加载器");
        using(var z=ZipFile.OpenRead(zip)){
            foreach(var entry in z.Entries){
                if(entry.Name.Length==0)continue;
                string rel=entry.FullName.Replace('/','\\');
                if(rel.Equals("changelog.txt",CI))continue;
                string dst=Game(rel);
                if(F.Exists(dst)){
                    string probe=P.Combine(temp,"existing.bin");
                    entry.ExtractToFile(probe,true);
                    Check(Sha(probe)==Sha(dst),"已有不同版本的文件，未覆盖。请先备份并核对加载器。\r\n"+rel);
                }else entry.ExtractToFile(Add(rel));
            }
        }
    }
    void ProvideLibraries(){
        var v=FileVersionInfo.GetVersionInfo(Game("UnityPlayer.dll"));
        if(v.FileMajorPart!=2019||v.FileMinorPart!=4||v.FileBuildPart!=26){
            say("其他 Unity 版本将由加载器在首次启动时获取对应文件。");return;
        }
        string rel=@"BepInEx\unity-libs\"+Lib;
        if(Same(Game(rel),LibHash))return;
        var lib=Obtain(Lib,LibHash,"https://unity.bepinex.dev/libraries/"+Lib,"首次启动所需的 Unity 基础库");
        F.Copy(lib,Add(rel));
    }
    void ProvideMod(){
        if(!Same(Game(PluginPath),PluginHash)){
            string dst=Add(PluginPath);
            string bundle=P.Combine(source,Plugin);
            if(F.Exists(bundle))F.Copy(bundle,dst);
            else{
                string zip=Obtain(Mod,ModHash,Release+Mod,"战役扩展 1.2.3 版");
                using(var z=ZipFile.OpenRead(zip)){
                    var entry=z.GetEntry(PluginPath.Replace('\\','/'));
                    Check(entry!=null&&entry.Length==20112896,"安装包中缺少正确的 1.2.3 版插件。");entry.ExtractToFile(dst);
                }
            }
            Check(Same(dst,PluginHash),"战役扩展插件校验失败。请重新解压本安装包，勿使用来历不明的 DLL。");
        }
        for(int i=0;i<Files.Length;i++){
            using(var stream=typeof(Installer).Assembly.GetManifestResourceStream("file"+i))
            using(var output=F.Create(Add(Files[i])))stream.CopyTo(output);
        }
    }
    void BackupFile(string rel){
        string from=Game(rel),to=Child(backup,rel);
        if(!F.Exists(from)||F.Exists(to))return;
        Parent(to);F.Copy(from,to);
        Check(Sha(from)==Sha(to),"备份校验未通过，已停止。"+rel);
    }
    void SaveBeforeInstall(){
        say("正在备份旧插件、脚本和 MOD 存档…");
        Guard(backupBase);
        D.CreateDirectory(backup);
        foreach(var item in plan)BackupFile(item);
        BackupFile(PluginPath);
        foreach(var f in Tree(Game(@"BepInEx\saves")))BackupFile(f.Substring(root.Length+1));
        F.WriteAllLines(P.Combine(backup,"安装清单.txt"),plan.Select(item=>(F.Exists(Game(item))?"替换  ":"新增  ")+item),Encoding.UTF8);
    }
    void WriteOne(string item,string src,bool restore){
        string dest=Game(item);
        if(!D.Exists(P.GetDirectoryName(dest))){
            var dirs=new Stack<string>();
            for(var dir=P.GetDirectoryName(dest);!D.Exists(dir);dir=P.GetDirectoryName(dir))dirs.Push(dir);
            foreach(var d in dirs){D.CreateDirectory(d);created.Add(d);}
        }
        var scratch=dest+"."+Guid.NewGuid().ToString("N").Substring(0,10)+".tmp";
        try{
            F.Copy(src,scratch,false);
            if(F.Exists(dest)){
                if(!restore)Check(Same(dest,Sha(Child(backup,item))),"文件已变化，停止安装。"+item);
                F.Replace(scratch,dest,null);
            }else F.Move(scratch,dest);
            if(!restore)applied.Add(item);
            Check(Sha(dest)==Sha(src),"写入后核对失败。"+item);
        }finally{if(F.Exists(scratch))F.Delete(scratch);}
    }
    void Commit(){
        try{
            say("正在写入文件…");
            foreach(var item in plan)WriteOne(item,Child(stage,item),false);
            say("正在核对安装结果…");
            Check(!Validate(),"加载器复核未通过。");
            Check(Same(Game(PluginPath),PluginHash),"安装后插件校验失败。");
        }catch(Exception error){
            bool clean=true;
            applied.Reverse();
            foreach(var item in applied){
                try{
                    string prev=Child(backup,item);
                    if(F.Exists(prev))WriteOne(item,prev,true);
                    else F.Delete(Game(item));
                }catch{clean=false;}
            }
            created.Reverse();
            foreach(var dir in created)try{if(!D.EnumerateFileSystemEntries(dir).Any())D.Delete(dir,false);}catch{}
            throw new InvalidOperationException("写入失败。请退出游戏并检查文件占用、空间及写入权限。\r\n"+
              (clean?"已撤销本次写入。":"部分文件未能还原，请使用备份恢复。")+"\r\n"+backup+"\r\n"+error.Message,error);
        }
    }
    public string Run(){
        string key=Guid.NewGuid().ToString("N").Substring(0,12);
        temp=P.Combine(P.GetTempPath(),"uwd-"+key);
        stage=P.Combine(temp,"stage");
        backup=P.Combine(backupBase,DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+key);
        using(var mutex=new Mutex(false,@"Local\UntilWeDieStoryExpansionSetup")){
            try{Check(mutex.WaitOne(0),"已有另一个安装程序正在运行。请等待它结束。");}catch(AbandonedMutexException){}
            try{
                bool needLoader=Validate();
                D.CreateDirectory(stage);
                ProvideMod();
                if(needLoader)ProvideLoader();
                if(Fresh)ProvideLibraries();
                Stopped();
                SaveBeforeInstall();
                Stopped();
                Commit();
                return backup;
            }finally{
                try{if(D.Exists(temp))D.Delete(temp,true);}catch{}
                mutex.ReleaseMutex();
            }
        }
    }
}

internal sealed class SetupWindow:Form{
    readonly TextBox folder=new TextBox();
    readonly Label status=new Label();
    readonly Button browse=new Button(), start=new Button();
    readonly string source=AppDomain.CurrentDomain.BaseDirectory;
    bool busy,done;
    static string[] SteamRoots(){
        var paths=new List<string>();
        var steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
        if(!String.IsNullOrWhiteSpace(steam))paths.Add(steam);
        paths.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam"));
        foreach(string dir in paths.ToArray()){
            var db=Path.Combine(dir,@"steamapps\libraryfolders.vdf");
            if(File.Exists(db))foreach(string line in File.ReadLines(db)){
                Match m=Regex.Match(line,"^\\s*\"path\"\\s*\"([^\"]+)\"");
                if(m.Success)paths.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
            }
        }
        return paths.Where(x=>!x.StartsWith(@"\")).Select(p=>Path.Combine(p,@"steamapps\common\Until We Die")).ToArray();
    }
    static bool LooksLikeGame(string dir){return File.Exists(Path.Combine(dir,Installer.Exe));}
    static void Place(Control parent,Control c,int x,int y,int w,int h,string text){
        c.SetBounds(x,y,w,h);c.Text=text;parent.Controls.Add(c);
    }
    public SetupWindow(){
        bool fresh=Installer.Fresh;
        Text="誓死坚守 · 战役扩展　v1.2.3";
        Font=new Font("Microsoft YaHei UI",10F);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(605,340);StartPosition=FormStartPosition.CenterScreen;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;BackColor=Color.FromArgb(245,248,249);
        var title=new Label();title.Font=new Font(Font.FontFamily,16F,FontStyle.Bold);
        Place(this,title,22,18,561,42,fresh?"新玩家安装　/　Windows x64":"老玩家更新　/　Windows x64");
        Place(this,new Label(),24,68,557,55,fresh?"请先退出游戏。安装程序会核对 1.2.3 版插件，按需从官方下载加载器及首次启动依赖。已有 MOD 存档会另行备份。":"请先退出游戏。更新前自动备份旧插件、启动脚本和 MOD 存档。保留现有加载器及其他 MOD。");
        Place(this,new Label(),24,128,560,25,"选择包含 Until We Die.exe 的游戏目录");
        Place(this,folder,24,156,462,30,"");
        Place(this,browse,494,153,87,34,"浏览…");
        Place(this,status,24,206,555,59,"可在 Steam 右键游戏，选择“管理 → 浏览本地文件”，复制目录到上方。");
        status.ForeColor=Color.FromArgb(14,80,81);
        Place(this,start,380,273,201,45,fresh?"开始安装":"备份并更新");
        start.BackColor=Color.FromArgb(18,86,89);start.ForeColor=Color.White;start.FlatStyle=FlatStyle.Flat;
        try{
            var candidates=LooksLikeGame(source)?new[]{source}:SteamRoots().Where(LooksLikeGame).Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if(candidates.Length==1){folder.Text=candidates[0];status.Text="已找到游戏，请确认上方位置。完成后通过“三关选关.bat”启动。";}
        }catch{}
        browse.Click+=delegate{
            using(var dlg=new FolderBrowserDialog()){
                dlg.ShowNewFolderButton=false;dlg.Description="选择含有 Until We Die.exe 的文件夹";
                if(Directory.Exists(folder.Text))dlg.SelectedPath=folder.Text;
                if(dlg.ShowDialog(this)==DialogResult.OK)folder.Text=dlg.SelectedPath;
            }
        };
        FormClosing+=(o,e)=>{if(busy)e.Cancel=true;};
        start.Click+=delegate{
            if(done){Close();return;}
            string path=folder.Text.Trim().Trim('"');
            if(String.IsNullOrEmpty(path)){status.Text="请先选择游戏本体目录。";return;}
            busy=true;start.Enabled=folder.Enabled=browse.Enabled=false;
            ThreadPool.QueueUserWorkItem(delegate{
                string backup=null,error=null;
                try{
                    string backups=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"UntilWeDie-StoryExpansion\Backups");
                    backup=new Installer(path,source,backups,s=>BeginInvoke(new Action(()=>status.Text=s))).Run();
                }catch(UnauthorizedAccessException){error="没有写入权限。请检查游戏目录和备份目录权限，或在 Steam 中将游戏移至可写入的库。";}
                catch(BadImageFormatException){error="加载器文件不匹配或已损坏。请检查是否为 64 位 BepInEx 6 Unity.IL2CPP。";}
                catch(Exception e){error="未完成安装，请核对路径、文件版本和文件占用情况。\r\n"+e.Message;}
                BeginInvoke(new Action(delegate{
                    busy=false;start.Enabled=true;
                    if(error!=null){
                        folder.Enabled=browse.Enabled=true;status.Text="本次安装未完成。请按弹窗提示处理后重试。";
                        MessageBox.Show(this,error,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
                    }
                    done=true;start.Text="完成";status.Text="安装成功。请在游戏目录双击“三关选关.bat”。首次启动生成文件需要一些时间。";
                    MessageBox.Show(this,"已完成。请在游戏目录双击“三关选关.bat”，在游戏设置中点击场景名称切换关卡。\r\n\r\n本次备份及文件清单\r\n"+backup,Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                    try{Process.Start("explorer.exe","/select,\""+Path.Combine(Path.GetFullPath(path),"三关选关.bat")+"\"");}catch{}
                }));
            });
        };
    }
    [STAThread]static void Main(){Application.EnableVisualStyles();Application.Run(new SetupWindow());}
}
