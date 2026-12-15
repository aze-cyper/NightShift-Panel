using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Diagnostics;

class Link {
    public const string Game="PUKEY_GODDESS_SHOT_TRICK";
    public const string Release="8bb647d1ef6093e364cac64c68a36d8827005cea09fc82f263f59a5d5bfd3aad";
    const string Binary="498b3bd52c0a5b8131d474858ada084de1a419ed41862414fde3948dd8784297";
    public string root,src,win,mod,exe,loader,disabled,request,live;
    public Link(string folder){
        root=folder;src=Path.Combine(root,"panel");
        win=Path.Combine(root,Game.Replace('_',' '),Game,"Binaries","Win64");
        if(!Directory.Exists(win) && !Path.GetFileName(root).StartsWith("check-")){
            var parentDir=Directory.GetParent(Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar));
            string parent=parentDir==null?root:parentDir.FullName;
            string nearby=Path.Combine(parent,Game.Replace('_',' '),Game,"Binaries","Win64");
            if(Directory.Exists(nearby))win=nearby;
        }
        exe=Path.Combine(win,Game+"-Win64-Shipping.exe");
        loader=Path.Combine(win,"dwmapi.dll");disabled=loader+".BacchusPanel.off";
        mod=Path.Combine(win,"ue4ss","Mods","BacchusPanel");
        request=Path.Combine(mod,"request.txt");live=Path.Combine(mod,"live.txt");
    }
    public static string Hash(Stream stream){
        using(var h=SHA256.Create()) return BitConverter.ToString(h.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
    }
    public static string Digest(string path){using(var s=File.OpenRead(path))return Hash(s);}
    public bool Installed{get{return File.Exists(Path.Combine(mod,"panel.version"));}}
    public bool Enabled{get{return Installed && File.Exists(loader);}}
    public bool Running{get{
        return Process.GetProcessesByName(Game+"-Win64-Shipping").Length>0;
    }}
    public void VerifyGame(){
        if(!File.Exists(exe)||Digest(exe)!=Binary)throw new Exception("游戏版本不匹配，未启动或安装。");
    }
    public void Install(){
        VerifyGame();
        if(Running)throw new Exception("请退出游戏后再启用联动。");
        Setup();
    }
    public void Setup(){
        string zip=Path.Combine(src,"ue4ss.zip"), dest=Path.Combine(win,"ue4ss");
        if(!File.Exists(zip)||Digest(zip)!=Release)throw new Exception("请先运行 panel 下的 Fetch-UE4SS.ps1 下载并校验对应版本。");
        using(var z=ZipFile.OpenRead(zip)){
            if(!Installed){
                if(Directory.Exists(dest)||File.Exists(loader)||File.Exists(disabled))
                    throw new Exception("已有其他 UE4SS 或 dwmapi.dll，已停止安装，未覆盖。");
                string tmp=Path.Combine(win,"panel-"+Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(tmp);
                foreach(string name in new[]{"UE4SS.dll","LICENSE","UE4SS-settings.ini"}){
                    z.GetEntry("ue4ss/"+name).ExtractToFile(Path.Combine(tmp,name));
                }
                string mods=Path.Combine(tmp,"Mods"), bp=Path.Combine(mods,"BacchusPanel");
                Directory.CreateDirectory(Path.Combine(bp,"Scripts"));
                File.WriteAllText(Path.Combine(mods,"mods.txt"),"BacchusPanel : 1\r\n",Encoding.ASCII);
                File.Copy(Path.Combine(src,"main.lua"),Path.Combine(bp,"Scripts","main.lua"));
                File.WriteAllText(Path.Combine(bp,"panel.version"),Release);
                Directory.Move(tmp,dest);
            }
            if(File.ReadAllText(Path.Combine(mod,"panel.version"))!=Release)throw new Exception("联动组件版本不符。");
            var entry=z.GetEntry("dwmapi.dll");
            string valid;
            using(var s=entry.Open())valid=Hash(s);
            foreach(var path in new[]{disabled,loader})
                if(File.Exists(path)&&Digest(path)!=valid)throw new Exception("发现其他组件，未覆盖。");
            using(var s=z.GetEntry("ue4ss/UE4SS.dll").Open())
                if(Digest(Path.Combine(dest,"UE4SS.dll"))!=Hash(s))throw new Exception("UE4SS 主文件不匹配。");
            string lua=Path.Combine(mod,"Scripts","main.lua");
            if(Digest(lua)!=Digest(Path.Combine(src,"main.lua")))File.Copy(Path.Combine(src,"main.lua"),lua,true);
            if(!File.Exists(loader)){
                if(!File.Exists(disabled))entry.ExtractToFile(disabled);
                if(Digest(disabled)!=valid)throw new Exception("组件校验失败。");
                File.Move(disabled,loader);
            }
        }
    }
    public void Disable(){
        if(Running)throw new Exception("请退出游戏后再停用。");
        if(!Enabled)return;
        string zip=Path.Combine(src,"ue4ss.zip");
        if(Digest(zip)!=Release)throw new Exception("组件校验失败。");
        using(var z=ZipFile.OpenRead(zip))
        using(var s=z.GetEntry("dwmapi.dll").Open())
            if(Hash(s)!=Digest(loader))throw new Exception("组件已被其他程序替换，未移动。");
        File.Move(loader,disabled);
        if(File.Exists(request))File.Delete(request);
    }
    public string Send(IEnumerable<string> fields){
        if(!Enabled)throw new Exception("请退出游戏，先启用联动。");
        string id=DateTime.UtcNow.Ticks.ToString();
        string tmp=request+"."+id;
        File.WriteAllLines(tmp,new[]{id}.Concat(fields),Encoding.ASCII);
        for(int i=0;;i++){
            try{
                if(File.Exists(request))File.Replace(tmp,request,null);
                else File.Move(tmp,request);
                break;
            }catch(IOException){if(i==5)throw;System.Threading.Thread.Sleep(30);}
        }
        return id;
    }
    public Dictionary<string,string> Read(){
        try{
            if(!Enabled || !File.Exists(live) || (DateTime.UtcNow-File.GetLastWriteTimeUtc(live)).TotalSeconds>4)return null;
            var data=File.ReadAllLines(live).Select(a=>a.Split('=')).Where(a=>a.Length==2).ToDictionary(a=>a[0],a=>a[1]);
            if(data.ContainsKey("end")&&data.ContainsKey("phase")&&data.ContainsKey("id"))return data;
        }catch(IOException){}catch(ArgumentException){}
        return null;
    }
    public void Start(){
        if(Running)throw new Exception("游戏已运行。");
        VerifyGame();
        Process.Start(new ProcessStartInfo(exe){WorkingDirectory=win,UseShellExecute=false});
    }
}
