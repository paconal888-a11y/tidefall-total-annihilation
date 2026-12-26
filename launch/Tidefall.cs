// SPDX-License-Identifier: GPL-3.0-or-later
// Windows x64, .NET Framework 4.8, C# 5
using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;
using P=System.IO.Path;

[assembly:System.Reflection.AssemblyTitle("Tidefall 2.8 Combat Preview H12")]
[assembly:System.Reflection.AssemblyDescription("Tidefall • Windows x64 public preview")]
[assembly:System.Reflection.AssemblyVersion("2.8.12.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("2.8.0-h12")]

static class Tidefall {
    static readonly string Here=AppDomain.CurrentDomain.BaseDirectory;
    static readonly string Root=Directory.GetParent(Here.TrimEnd('\\')).FullName;
    static readonly string Game=P.Combine(Root,@"release\tidefall-beta.exe");
    static readonly string Content=P.Combine(Root,"content");
    static readonly string Local=P.Combine(Environment.GetEnvironmentVariable("LOCALAPPDATA")??Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Tidefall","Public28H12");
    static readonly UTF8Encoding U=new UTF8Encoding(false);
    static bool AdaptiveRequested=false;
    static bool RememberScale=false;
    static readonly string ScaleFile=P.Combine(Local,"battle-scale.txt");
    // 명령행의 일시 지정과 낮은 그래픽 모드는 평소 선택을 덮어쓰지 않는다.
    static bool SavedScale(){
        try { return File.Exists(ScaleFile)&&File.ReadAllText(ScaleFile,U).Trim()=="adaptive"; }
        catch(IOException){ return false; }
        catch(UnauthorizedAccessException){ return false; }
    }
    static void RememberBattleScale() {
        if(!RememberScale||!AdaptiveAvailable)return;
        try { File.WriteAllText(ScaleFile,AdaptiveRequested?"adaptive":"fixed",U); }
        catch(IOException){ }
        catch(UnauthorizedAccessException){ }
    }
    static bool FixedScale=false;
    static bool AdaptiveAvailable { get {return !SafeGraphics&&!FixedScale;} }
    static bool UseAdaptive { get {return AdaptiveAvailable&&AdaptiveRequested;} }
    static bool ko=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ko";
    static string L(string en,string kr) {return ko?kr:en;}
    static string Hash(string path) {
        using(var h=SHA256.Create()) using(var f=File.OpenRead(path))
            return BitConverter.ToString(h.ComputeHash(f)).Replace("-","");
    }
    static bool Has(string path,string file) {return !String.IsNullOrWhiteSpace(path)&&File.Exists(P.Combine(path,file));}
    static void Need(string path) {
        if(!File.Exists(path)||new FileInfo(path).Length<1) throw new IOException(L("Missing or empty file","파일이 없거나 비어 있습니다")+"\n"+path);
    }
    static string Reg(string key,string item) {try {return Registry.GetValue(key,item,null) as string;}catch{return null;}}
    static IEnumerable<string> Find(string kind) {
        string stored=P.Combine(Local,kind+".txt");
        if(File.Exists(stored))yield return File.ReadAllText(stored,U).Trim();
        if(kind=="ta") {
            yield return Environment.GetEnvironmentVariable("TA_REBORN_GAME_DIR");
            string steam=Reg(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath")??P.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
            yield return P.Combine(steam,@"steamapps\common\Total Annihilation");
            string vdf=P.Combine(steam,@"steamapps\libraryfolders.vdf");
            string[] lines={};
            try {if(File.Exists(vdf))lines=File.ReadAllLines(vdf);}catch(IOException){}catch(UnauthorizedAccessException){}
            foreach(var s in lines) {
                var m=Regex.Match(s,"\"path\"\\s+\"([^\"]+)\"");
                if(m.Success)yield return P.Combine(m.Groups[1].Value.Replace(@"\\",@"\"),@"steamapps\common\Total Annihilation");
            }
            foreach(string sub in new[]{@"SOFTWARE\WOW6432Node\",@"SOFTWARE\"})
                yield return Reg(@"HKEY_LOCAL_MACHINE\"+sub+@"GOG.com\Games\1207658880","path");
        } else if(kind=="reborn"){
            string a=Environment.GetEnvironmentVariable("TA_REBORN_ASSETS");
            
            if(!String.IsNullOrEmpty(a))yield return P.Combine(a,@"..\..");
            foreach(var root in new[]{Root,P.Combine(Root,".."),P.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads")}) {
                yield return P.Combine(root,"TA Reborn");
                yield return P.Combine(root,"engine","TA Reborn");
                yield return P.Combine(root,@"TA Reborn\TA Reborn");
                yield return P.Combine(root,@"TA-Reborn-1.1.6-windows-x64\TA Reborn"); yield return P.Combine(root,@"TA-Reborn-1.1.4-windows-x64\TA Reborn");
            }
            yield return P.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"TA Reborn");
            yield return P.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Programs\TA Reborn");
        }
        foreach(var d in DriveInfo.GetDrives().Where(v=>v.DriveType==DriveType.Fixed)) {
            var dirs=kind=="ta"?new[]{@"GOG Games\Total Annihilation",@"Games\Total Annihilation",@"SteamLibrary\steamapps\common\Total Annihilation"}:
                new[]{@"Games\TA Reborn",@"TA Reborn"};
            foreach(var dir in dirs)yield return P.Combine(d.Name,dir);
        }
    }
    static bool Matches(string folder,string file,string expected) {
        try {return Has(folder,file)&&Hash(P.Combine(folder,file))==expected;}
        catch(IOException) {return false;} catch(UnauthorizedAccessException) {return false;}
    }
    static bool SupportedRuntime(string path) {
        if(!Has(path,"ta-reborn.exe"))return false;
        try {
            var fingerprint=Hash(P.Combine(path,"ta-reborn.exe"));
            return fingerprint=="F72CC2F92132B0FCED8F2ED6C18FC4EDEEB908FEA51C77464356E3B58792E398" || fingerprint=="CC6FC40441B525E0A03B1EDF4375967832014D50449DA81E3B41B82DE0C805E6";
        } catch(IOException) {return false;} catch(UnauthorizedAccessException) {return false;}
    }
    static string Locate(string kind) {
        var v=Find(kind).FirstOrDefault(p=>kind=="ta"?Has(p,"totala1.hpi")&&Has(p,"totala2.hpi"):Directory.Exists(P.Combine(p??"", @"assets\reborn\maps"))&&SupportedRuntime(p));
        return v==null?"":P.GetFullPath(v);
    }
    static string NeedDir(string path,string label) {
        if(String.IsNullOrWhiteSpace(path)||!Directory.Exists(path)) throw new IOException(label+"  "+L("Select the installation folder.","설치 폴더를 선택해 주세요."));
        return P.GetFullPath(path).TrimEnd('\\','/')+"\\";
    }
    static string Quote(string s) {return "\""+s.TrimEnd('\\','/')+"\"";}
    static IEnumerable<string> Files(string path){
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0) throw new IOException(L("Unsupported link","연결 폴더는 지원하지 않습니다")+" "+path);
        foreach(var f in Directory.GetFiles(path)){
            if((File.GetAttributes(f)&FileAttributes.ReparsePoint)!=0 ||
               new[]{".exe",".dll",".cmd",".bat",".ps1",".hpi",".gp3",".ccx",".ufo",".gpf"}.Contains(P.GetExtension(f).ToLowerInvariant()))
                throw new IOException(L("Unexpected package file","배포본에 포함할 수 없는 파일")+" "+f);
            yield return f;
        }
        foreach(var d in Directory.GetDirectories(path)) foreach(var f in Files(d)) yield return f;
    }
    // Explicit verification only. A normal launch should not reread the entire package.
    static void VerifyManifest(string name,int count) {
        string list=P.Combine(Root,name);
        Need(list);
        var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var line in File.ReadLines(list,U)) {
            var m=Regex.Match(line,@"\A([0-9a-f]{64})  ([^\\:\r\n]+)\z");
            var rel=m.Groups[2].Value;
            if(!m.Success || !seen.Add(rel) || rel.Split('/').Any(i=>i==""||i=="."||i==".."||i!=i.TrimEnd(' ','.')))
                throw new IOException(L("Invalid file list","파일 목록을 확인하세요")+"  "+name);
            string path=Root;
            foreach(var part in rel.Split('/')){
                path=P.Combine(path,part);
                if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
                    throw new IOException(L("Unsupported file link","연결된 파일은 검사할 수 없습니다")+"  "+rel);
            }
            if(!String.Equals(Hash(path),m.Groups[1].Value,StringComparison.OrdinalIgnoreCase))
                throw new IOException(L("File differs from this release. Extract a fresh copy.","파일이 배포본과 다릅니다. 새 폴더에 압축을 다시 풀어 주세요.")+"\n"+rel);
        }
        if(seen.Count!=count)throw new IOException(L("Unexpected file count","파일 수를 확인하세요")+"  "+name);
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet=System.Runtime.InteropServices.CharSet.Unicode, SetLastError=true)]
    static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFile(
        string path, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);
    static void CheckProfile(string profile) {
        var path=P.GetFullPath(profile);
        var message=L("Cannot write to the profile folder","프로필 폴더에 쓸 수 없습니다");
        while(!Directory.Exists(path)) {
            if(File.Exists(path)) throw new IOException(message+"  "+path);
            var parent=Directory.GetParent(path);
            if(parent==null) throw new IOException(message+"  "+profile);
            path=parent.FullName;
        }
        // FILE_ADD_SUBDIRECTORY, FILE_ADD_FILE. OPEN_EXISTING + FILE_FLAG_BACKUP_SEMANTICS.
        uint access=path==profile?6u:4u;
        using(var h=CreateFile(path,access,7u,IntPtr.Zero,3u,0x02000000u,IntPtr.Zero)) {
            if(h.IsInvalid) throw new IOException(message+"  "+path);
        }
    }
    static string Run(string action,string mode,string ta,string reborn) {
        if(!Environment.Is64BitOperatingSystem)throw new Exception("Windows x64");
        string[] mods=mode=="sectors"?new[]{"sectors","armada"}:mode=="base"?new string[0]:null;
        if(mods==null)throw new ArgumentException("--mode base | sectors");
        ta=NeedDir(ta,"Total Annihilation");
        reborn=NeedDir(reborn,"TA Reborn");
        foreach(var f in new[]{"totala1.hpi","totala2.hpi"}) {
            string a=P.Combine(ta,f);Need(a);
            using(var reader=new BinaryReader(File.OpenRead(a)))if(reader.BaseStream.Length<20||reader.ReadUInt32()!=0x49504148u)throw new IOException(L("Invalid TA archive","TA 아카이브를 읽을 수 없습니다")+" "+a);
        }
        foreach(var f in new[]{"ta-reborn.exe","dxcompiler.dll","vcruntime140.dll"})Need(P.Combine(reborn,f));
        if(Hash(P.Combine(reborn,"dxcompiler.dll"))!="0689E2FEE0A1C9DF8662A59680469F24E2A3AD7CE6BBBCC9284F7A83172BFC59"||
           Hash(P.Combine(reborn,"vcruntime140.dll"))!="EB1EE979BF02324712346E5BDBFC59C785388BC50D18CC2688AAE4B0734915A0"||
           !SupportedRuntime(reborn))
            throw new IOException(L("Use the official Windows x64 1.1.6 or 1.1.4 ZIP extracted folder.","공식 Windows x64 1.1.6 또는 1.1.4 ZIP을 압축 해제한 폴더를 선택하세요."));
        if(!Directory.Exists(P.Combine(reborn,@"assets\reborn\maps")) || !Directory.EnumerateFiles(P.Combine(reborn,@"assets\reborn\maps"),"*.tnt").Any())
            throw new IOException(L("Missing TA Reborn assets","TA Reborn 자료가 없습니다")+" "+reborn);
        Need(Game);Need(P.Combine(Root,@"release\lang\ko.toml"));Need(P.Combine(Here,"defaults.toml"));
        string defaults=File.ReadAllText(P.Combine(Here,"defaults.toml"),U).Replace("@LANG@",ko?"ko":"en").Replace("@MODS@",String.Join(",",mods.Select(Quote)));
        foreach(string id in mods) {
            var dir=P.Combine(Content,id);var mf=P.Combine(dir,"mod.toml");Need(mf);
            if(!Regex.IsMatch(File.ReadAllText(mf,U),"(?m)^\\s*id\\s*=\\s*\""+id+"\"\\s*$")) throw new IOException(L("Wrong mod ID","모드 ID 불일치")+" "+mf);
            foreach(var file in Files(dir))Need(file);
        }
        if(mode!="base") {
            string armada=P.Combine(Content,"armada");
            foreach(string id in new[]{"cxdeus","cxdock","axpelag","axdock","axaurora","cxumbra"}) {
                var unit=P.Combine(armada,"units",id+".fbi");
                Need(unit);Need(P.Combine(armada,"objects3d",id+".3do"));Need(P.Combine(armada,"scripts",id+".cob"));
                if(!Regex.IsMatch(File.ReadAllText(unit,U),@"(?im)^\s*UnitName\s*=\s*"+id+@"\s*;"))
                    throw new IOException(L("Wrong unit ID","유닛 ID 불일치")+" "+unit);
            }
            foreach(var f in new[]{@"download\tidefall.tdf",@"textures\cxdeus.gaf",@"textures\tfdock.gaf",@"textures\tfnaval.gaf",@"weapons\dxcrown.tdf",@"weapons\axaurora.tdf"})
                Need(P.Combine(armada,f));
            foreach(var entry in new Dictionary<string,int>{{"Anvil Zero",1920},{"Ashen Caldera",1280},{"Blackwater Divide",1280},{"Broken Halo",1280},{"Caldera Reach",1280},{"Chromium Narrows",1920},{"Copper Meridian",1280},{"Driftglass Sound",1280},{"Frostwake Strait",1280},{"Kiln Pass",1280},{"Night Tides",1536},{"Saffron Delta",1536},{"Switchyard",1792},{"Vesper Sound",1280},{"Viridian Cross",1280},{"White Knives",1280}}) {
                string map=entry.Key; int side=entry.Value;
                string path=P.Combine(Content,@"sectors\maps",map);
                Need(path+".ota");Need(path+".tnt");
                if(!Regex.IsMatch(File.ReadAllText(path+".ota",U),@"(?im)^\s*missionname\s*=\s*"+Regex.Escape(map)+@"\s*;"))
                    throw new IOException(L("Map name mismatch","전장 이름 불일치")+" "+map);
                using(var reader=new BinaryReader(File.OpenRead(path+".tnt"))) {
                    if(reader.BaseStream.Length<(long)side*side ||reader.ReadUInt32()!=8192||reader.ReadUInt32()!=side||reader.ReadUInt32()!=side)
                        throw new IOException(L("Invalid map dimensions","전장 크기를 확인해 주세요")+" "+map);
                }
            }
        }
        var detail=(mode=="sectors"?"Tidefall":L("Original TA","TA 원본"))+"  ·  "+(ko?"한국어":"English")+"\nTA  "+ta+"\nReborn  "+reborn;
        bool smoke=action=="--smoke";
        string profile=smoke?P.Combine(Local,"QA",Guid.NewGuid().ToString("N")):P.Combine(Local,Drill?"drill":mode);
        string configDir=P.Combine(profile,"TA Reborn"),config=P.Combine(configDir,"config.toml");
        string status=detail+"\n"+L("Profile","프로필")+"  "+profile;
        if(action=="--check") {
            VerifyManifest("FILES.sha256",83);
            CheckProfile(profile);
            string scale=SafeGraphics?L("Low graphics","낮은 그래픽"):UseAdaptive?L("Adaptive resolution","전투 중 해상도 자동 조절"):L("Fixed render scale","렌더 배율 고정");
            return L("File checks passed","파일 검사 통과")+"\n"+status+"\n"+scale+
                (mode=="sectors"?L("\n16 maps · 2 flagships · 2 shipyards · 2 shields","\n전장 16개 · 기함 2척 · 전용 조선소 2개 · 광역 방어막 2종"):"");
        }
        if(action!="--plan") {
            Directory.CreateDirectory(configDir);
            if(mode!="base")defaults=defaults.Replace("[mods]","[mods]\nextra_dir = \"../content\"");
            if(smoke)defaults=defaults.Replace("master = 0.58","master = 0.0");
            if(!File.Exists(config))File.WriteAllText(config,defaults,U);
        }
        if(action=="--prepare")return L("Profile prepared","프로필 준비 완료")+"\n"+status;
        bool first=!File.Exists(P.Combine(profile,"skirmish.opened"));
        string firstMap=mode=="sectors"?"Caldera Reach":"Painted Desert";
        string startAt;
        switch(Destination) {
            case "skirmish":startAt=first?" --skirmish-map "+Quote(firstMap):" --open-skirmish";break;
            case "campaign":startAt=" --open-campaign";break;
            case "home":startAt="";break;
            default:startAt=" --open "+Destination;break;
        }
        var start=new ProcessStartInfo(Game,"--game-dir "+Quote(ta)+" --skip-intro"+(Stage==null?startAt:" --demo stage")+(mode=="base"?" --no-mods":""));
        if(SafeGraphics)start.Arguments+=" --safe-graphics";
        start.UseShellExecute=false;
        start.WorkingDirectory=P.GetDirectoryName(Game);
        var e=start.EnvironmentVariables;
        foreach(var key in e.Keys.Cast<string>().Where(k=>k.StartsWith("TA_",StringComparison.OrdinalIgnoreCase)||k.StartsWith("TIDEFALL_",StringComparison.OrdinalIgnoreCase)).ToArray())e.Remove(key);
        e["APPDATA"]=profile;e["LOCALAPPDATA"]=P.Combine(profile,"cache");
        e["TA_REBORN_ASSETS"]=P.Combine(reborn,@"assets\reborn");
        // The engine reads TA_LANG before config.gameplay.language. Saves stay visible across languages.
        e["TA_LANG"]=ko?"ko":"en";e["TA_PICTURES"]=P.Combine(profile,"Pictures");e["TA_VIDEOS"]=P.Combine(profile,"Videos");
        e["TA_PORTRAITS"]="1";e["TIDEFALL_UI"]="1";e["TIDEFALL_MESH"]="1";e["RAYON_NUM_THREADS"]="4";
        // Only this child process sees the session override. Keep the user's render_scale as the ceiling.
        if(UseAdaptive)e["TIDEFALL_ADAPTIVE"]="1";
        e["TIDEFALL_MESH_CACHE"]=P.Combine(Drill && !smoke ? P.Combine(Local,"sectors") : profile,@"cache\Tidefall");
        e["PATH"]=reborn+";"+e["PATH"];
        if(Drill) {
            e["TA_STAGE"]=Stage;e["TIDEFALL_DRILL"]="1";
            if(Breach)e["TIDEFALL_BREACH"]="1";
            if(smoke)e["TIDEFALL_DRILL_CHECK"]="1";
        }
        if(action=="--plan") {
            // Inspect the same ProcessStartInfo used by --play. No config writes and no child process.
            var lines=new List<string>{"CLIENT="+start.FileName,"ARGS="+start.Arguments,"WORKDIR="+start.WorkingDirectory,"ASSETS="+e["TA_REBORN_ASSETS"]};
            foreach(var k in new[]{"APPDATA","LOCALAPPDATA","TA_LANG","TIDEFALL_MESH_CACHE","TIDEFALL_ADAPTIVE","TIDEFALL_DRILL","TIDEFALL_BREACH"})
                if(e.ContainsKey(k))lines.Add(k+"="+e[k]);
            if(e.ContainsKey("TA_STAGE"))lines.Add("STAGE="+P.GetFileName(e["TA_STAGE"]));
            lines.Add("SAFE_GRAPHICS="+(start.Arguments.EndsWith(" --safe-graphics",StringComparison.Ordinal)?"1":"0"));
            return String.Join("\n",lines);
        }
        if(!smoke){
            File.WriteAllText(P.Combine(Local,"ta.txt"),ta,U);
            File.WriteAllText(P.Combine(Local,"reborn.txt"),reborn,U);
            File.WriteAllText(P.Combine(Local,"lang.txt"),ko?"ko":"en",U);
            var run=Process.Start(start);
            if(run==null)throw new IOException(L("Unable to start the game.","게임을 열지 못했습니다."));
            if(Drill && Application.MessageLoop)TrainingProcess=run;else run.Dispose();
            RememberBattleScale();
            if(!Drill)File.WriteAllText(P.Combine(Local,"mode.txt"),mode,U);
            if(!Drill && Destination=="skirmish")File.WriteAllText(P.Combine(profile,"skirmish.opened"),"1",U);
            return status;
        }
        string shot=P.Combine(profile,"lobby.png"),log=P.Combine(profile,"lobby.log");
        start.Arguments+=" --frames "+(Drill?"90":"75")+" --screenshot "+Quote(shot);
        start.RedirectStandardOutput=start.RedirectStandardError=true;start.StandardOutputEncoding=U;start.StandardErrorEncoding=U;start.CreateNoWindow=true;
        e["RUST_LOG"]="info";
        if(Stage!=null){e["TA_STAGE"]=Stage;e["TA_CAPTURE_FPS"]="30";}else e["TA_CAPTURE_FPS"]="0";
        Console.WriteLine(status+"\nLog  "+log);
        using(var proc=Process.Start(start)) {
            var stdout=proc.StandardOutput.ReadToEndAsync();var stderr=proc.StandardError.ReadToEndAsync();
            if(!proc.WaitForExit(240000)){proc.Kill();proc.WaitForExit();}
            File.WriteAllText(log,stdout.Result+"\n"+stderr.Result,U);
            if(proc.ExitCode!=0)throw new IOException(L("Game exited with an error","실행 오류")+" "+proc.ExitCode+"  "+log);
        }
        Need(shot);
        string output=File.ReadAllText(log,U);
        if(mods.Length>0&&(!output.Split('\n').Any(line=>line.Contains("mods mounted:")&&mods.All(id=>line.Contains(Quote(id))))||output.Contains("mods not loaded:")))throw new IOException(L("Check loaded mods","모드 로드 기록을 확인해 주세요")+"  "+log);
        return shot;
    }
    static string RebornRoot(string path) {
        if(String.IsNullOrWhiteSpace(path))return path;
        foreach(var sub in new[]{"","TA Reborn",@"TA Reborn\TA Reborn",@"TA-Reborn-1.1.6-windows-x64\TA Reborn",@"TA-Reborn-1.1.4-windows-x64\TA Reborn"}) {
            string folder=P.Combine(path,sub);
            if(Has(folder,"ta-reborn.exe"))return folder;
        }
        return path;
    }
    static string[] Modes() {return new[]{"base","sectors"};}
    static string DefaultMode() {
        string path=P.Combine(Local,"mode.txt");
        string mode=File.Exists(path)?File.ReadAllText(path,U).Trim():"";
        return Modes().Contains(mode)?mode:"sectors";
    }
    const string Zip="https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.6/TA-Reborn-1.1.6-windows-x64.zip";
    static int Gui(string mode,string ta,string reborn) {
        Application.EnableVisualStyles();
        using(var form=new Form())
        using(var tips=new ToolTip{AutoPopDelay=12000,InitialDelay=300,ReshowDelay=100}) {
            var bg=System.Drawing.Color.FromArgb(17,24,32);
            var panel=System.Drawing.Color.FromArgb(32,45,57);
            var mid=System.Drawing.Color.FromArgb(54,74,89);
            var ink=System.Drawing.Color.FromArgb(227,235,242);
            var soft=System.Drawing.Color.FromArgb(162,185,201);
            var gold=System.Drawing.Color.FromArgb(238,192,110);
            var dark=System.Drawing.Color.FromArgb(25,28,30);
            form.Text="Tidefall   ·   2.8 Combat Preview H12";
            form.Font=new System.Drawing.Font("Malgun Gothic",10f);
            form.BackColor=bg;form.ForeColor=ink;
            form.StartPosition=FormStartPosition.CenterScreen;
            form.FormBorderStyle=FormBorderStyle.FixedSingle;form.MaximizeBox=false;
            form.AutoScaleMode=AutoScaleMode.Dpi;form.AutoScaleDimensions=new System.Drawing.SizeF(96,96);
            form.ClientSize=new System.Drawing.Size(744,546);
            Func<int,int,int,int,Label> label=(x,y,w,h)=>new Label{Left=x,Top=y,Width=w,Height=h,TextAlign=System.Drawing.ContentAlignment.MiddleLeft,ForeColor=soft};
            Func<int,int,int,Button> button=(x,y,w)=>{
                var b=new Button{Left=x,Top=y,Width=w,Height=34,FlatStyle=FlatStyle.Flat,BackColor=panel,ForeColor=ink,Cursor=Cursors.Hand};
                b.FlatAppearance.BorderColor=mid;b.FlatAppearance.MouseOverBackColor=mid;return b;
            };
            Func<int,int,int,ComboBox> combo=(x,y,w)=>{
                var box=new ComboBox{Left=x,Top=y,Width=w,DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=panel,ForeColor=ink,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=24};
                box.DrawItem+=(sender,args)=>{
                    if(args.Index<0)return;
                    var active=(args.State&DrawItemState.Selected)!=0;
                    using(var brush=new System.Drawing.SolidBrush(active?mid:panel))args.Graphics.FillRectangle(brush,args.Bounds);
                    var area=args.Bounds;area.X+=5;area.Width-=9;
                    TextRenderer.DrawText(args.Graphics,box.Items[args.Index].ToString(),box.Font,area,ink,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
                };return box;
            };
            var title=label(25,13,210,48);title.Font=new System.Drawing.Font("Segoe UI",21f,System.Drawing.FontStyle.Bold);
            title.Text="T I D E F A L L"; title.ForeColor=ink;
            var tag=label(245,21,140,36);tag.Text="2.8 H12";tag.ForeColor=gold;
            var language=combo(586,25,130);
            var controls=button(402,22,166);
            form.Controls.Add(controls);
            controls.Click+=(s,e)=>MessageBox.Show(form,controls.AccessibleDescription,controls.Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
            language.Items.AddRange(new object[]{"English","한국어"});language.SelectedIndex=ko?1:0;
            var choice=combo(28,97,688);
            var version=label(27,65,552,28);
            var section=label(27,137,511,27);
            var destinations=new Button[Destinations.Length];
            int selected=Array.IndexOf(Destinations,Destination);
            var note=label(28,249,687,38);
            var sources=label(27,296,510,26);
            var options=Modes();var paths=new[]{ta,reborn};
            var labels=new[]{"Total Annihilation","TA Reborn"};
            var inputs=new TextBox[2];var buttons=new Button[2];
            for(int i=0;i<2;i++) {
                int n=i,y=333+i*42;
                var name=label(28,y-1,156,26);name.Text=labels[i];
                inputs[i]=new TextBox{Text=paths[i],Left=186,Top=y,Width=422,BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle};
                buttons[i]=button(620,y-5,96);
                buttons[i].Click+=(s,e)=>{
                    using(var dlg=new FolderBrowserDialog{Description=labels[n],ShowNewFolderButton=false,SelectedPath=inputs[n].Text})
                        if(dlg.ShowDialog(form)==DialogResult.OK)inputs[n].Text=n==1?RebornRoot(dlg.SelectedPath):dlg.SelectedPath;
                };
                form.Controls.AddRange(new Control[]{name,inputs[i],buttons[i]});
            }
            var link=new LinkLabel{Left=28,Top=414,Width=328,Height=31,LinkColor=soft,ActiveLinkColor=gold};
            link.LinkClicked+=(s,e)=>{try {Clipboard.SetText(Zip);link.Text=L("Address copied.","주소를 복사했습니다.");}catch{MessageBox.Show(form,Zip);}};
            var adaptive=new CheckBox{Left=166,Top=456,Width=273,Height=28,ForeColor=ink,Enabled=AdaptiveAvailable,Checked=UseAdaptive};
            var low=new CheckBox{Left=166,Top=488,Width=273,Height=28,ForeColor=ink,Checked=SafeGraphics};
            // Disabling adaptive resolution must not replace the user's choice when low graphics is cleared.
            adaptive.CheckedChanged+=(s,e)=>{if(AdaptiveAvailable)AdaptiveRequested=adaptive.Checked;};
            low.CheckedChanged+=(s,e)=>{
                SafeGraphics=low.Checked;
                adaptive.Enabled=AdaptiveAvailable;
                adaptive.Checked=UseAdaptive;
            };
            form.Controls.AddRange(new Control[]{adaptive,low});
            var drill=button(368,408,168);drill.ForeColor=gold;
            var breach=button(548,408,168);breach.ForeColor=gold;
            form.Controls.AddRange(new Control[]{drill,breach});
            var check=button(28,470,122);var play=button(451,463,265);
            play.Height=53;play.BackColor=gold;play.ForeColor=dark;play.Font=new System.Drawing.Font(form.Font,System.Drawing.FontStyle.Bold);
            play.FlatAppearance.BorderSize=0;play.FlatAppearance.MouseOverBackColor=System.Drawing.Color.FromArgb(255,213,143);
            form.AcceptButton=play;
            Action refresh=()=>{
                
                var details=ko?new[]{
                    "맵과 상대를 직접 선택합니다. 최근에 사용한 전장과 규칙이 유지됩니다.",
                    "선택한 구성의 저장 목록을 엽니다. 원본과 타이드폴은 별도로 저장됩니다.",
                    "같은 버전과 게임 구성을 사용하는 친구와 방을 만들거나 참가합니다.",
                    "전장 사이에서 영토를 확보하고 다음 공략 지역을 선택합니다.",
                    "설치된 원작의 캠페인을 선택합니다. 미션은 보유 자료에 따라 다릅니다.",
                    "이 구성으로 기록한 경기를 다시 봅니다.",
                    "커맨더의 기본 조작과 기지 건설부터 익힙니다.",
                    "게임의 메인 메뉴로 이동합니다."
                }:new[]{
                    "Choose a map and opponents. Your last setup is remembered.",
                    "Browse saves for this configuration. Original and Tidefall profiles are separate.",
                    "Create or join a lobby with friends on the same release and configuration.",
                    "Capture territory across battles and choose your next objective.",
                    "Choose a campaign from your installed game data.",
                    "Browse recorded battles for this configuration.",
                    "Learn commander controls and base building.",
                    "Open the main menu."
                };
                for(int i=0;i<destinations.Length;i++){
                    var b=destinations[i];b.ForeColor=i==selected?gold:ink;
                    b.FlatAppearance.BorderColor=i==selected?gold:mid;b.AccessibleDescription=details[i];
                }
                note.Text=details[selected];Destination=Destinations[selected];
                play.Text=ko ? new[]{"스커미시 시작","저장 목록 열기","대기실 열기","정복전 열기","캠페인 선택","리플레이 목록","훈련 시작","메인 메뉴 열기"}[selected] : "Open "+destinations[selected].Text;
            };
            for(int i=0;i<Destinations.Length;i++) {
                int n=i;var b=destinations[i]=button(28+(i%4)*174,169+(i/4)*41,166);
                b.Click+=(s,e)=>{selected=n;refresh();};form.Controls.Add(b);
            }
            Action translate=()=>{
                ko=language.SelectedIndex==1;
                int prev=choice.SelectedIndex;
                version.Text=L("Game data","게임 구성");section.Text=L("Play","플레이");sources.Text=L("Installation folders","설치 폴더");
                choice.Items.Clear();
                choice.Items.AddRange(new object[]{L("Original TA   ·   No add-ons","TA 원본   ·   추가 모드 없음"),
                    L("Tidefall   ·   16 maps, flagships and area shields","타이드폴   ·   전장 16개, 양 진영 기함과 광역 방어막")});
                choice.SelectedIndex=prev>=0?prev:Array.IndexOf(options,mode);
                string[] names=ko?new[]{"스커미시","저장 불러오기","협동 · 대전","정복전","캠페인","리플레이","훈련","메인 메뉴"}
                   :new[]{"Skirmish","Load game","Co-op / Versus","Conquest","Campaign","Replays","Tutorial","Main menu"};
                for(int i=0;i<names.Length;i++)destinations[i].Text=names[i];
                foreach(var b in buttons)b.Text=L("Browse…","찾기…");
                link.Text=L("Copy TA Reborn 1.1.6 link","TA Reborn 1.1.6 주소 복사");
                controls.Text=L("Tactical orders","전술 명령 안내");
                controls.AccessibleDescription=L(
                    "Tidefall single-player skirmish\nSelect mobile combat units. Point at an enemy for J, B or G.\n\nAlt+J   Joint strike. Time the approach of different units.\nAlt+B   Breach. Clear a nearby defense first.\nAlt+G   Strike and return. Go back to each unit's start point.\nAlt+E   Escort. Select ships and aircraft, then point at a friendly warship.\n\nHold Shift with a shortcut to preview before giving the order.",
                    "타이드폴 싱글 스커미시\n기동 병력을 선택하세요. J, B, G는 적을 가리킨 채 사용합니다.\n\nAlt+J   합동 공격으로 부대의 교전 시점을 맞춥니다.\nAlt+B   돌파 공격으로 주변 방어 시설을 먼저 제압합니다.\nAlt+G   표적을 공격한 뒤 각자의 출발 위치로 돌아갑니다.\nAlt+E   함선과 항공기를 선택하고 지킬 아군 수상 전투함을 가리키세요.\n\n단축키에 Shift를 더하면 명령을 내리기 전에 미리 볼 수 있습니다.");
                adaptive.Text=L("Auto-adjust battle resolution","전투 중 해상도 자동 조절");
                adaptive.AccessibleDescription=L(
                    "Adjusts the 3D view in heavy battles. Text and menus stay the same size.\nThe floor is 75% or your pre-battle scale, whichever is lower. Ray tracing disables scaling.",
                    "교전이 격해지면 3D 전장의 해상도만 낮춥니다. 레이 트레이싱 중에는 꺼집니다.\n최저 배율은 75%와 교전 전 배율 중 낮은 쪽입니다. 글자와 메뉴 크기는 유지됩니다.");
                tips.SetToolTip(adaptive,adaptive.AccessibleDescription);
                low.Text=L("Low graphics for this session","이번에만 낮은 그래픽으로 실행");
                low.AccessibleDescription=L("Turns off adaptive resolution for this session. Your saved settings stay intact.",
                    "이번 실행에서는 해상도 자동 조절이 꺼집니다. 저장된 그래픽 설정은 유지됩니다.");
                tips.SetToolTip(low,low.AccessibleDescription);
                drill.Text=L("Joint strike drill","합동 공격 훈련");
                drill.AccessibleDescription=L("Hover over the enemy reactor. Shift+Alt+J previews the timing. Alt+J orders a joint strike.",
                    "적 발전소에 마우스를 올리세요. Shift+Alt+J로 출발 순서를 보고 Alt+J로 합동 공격을 지시합니다.");
                breach.Text=L("Breach drill","돌파 공격 훈련");
                breach.AccessibleDescription=L("Point at the reactor. Shift+Alt+B previews the breach. Alt+B attacks the tower first.\nTry Alt+G to strike the reactor and return.",
                    "적 발전소를 가리키세요. Shift+Alt+B로 미리 보고 Alt+B로 방어탑부터 공격합니다.\n발전소를 공격한 뒤 복귀하려면 Alt+G를 누르세요.");
                tips.SetToolTip(drill,drill.AccessibleDescription);
                tips.SetToolTip(breach,breach.AccessibleDescription);
                check.Text=L("Verify files","파일 검사");refresh();
            };
            choice.SelectedIndexChanged+=(s,e)=>{if(choice.SelectedIndex>=0)refresh();};
            language.SelectedIndexChanged+=(s,e)=>translate();
            Action<bool> run=start=>{
                try {
                    form.UseWaitCursor=true;check.Enabled=play.Enabled=false;
                    var info=Run(start?"--play":"--check",options[choice.SelectedIndex],inputs[0].Text,inputs[1].Text);
                    if(start)form.Close();else MessageBox.Show(form,info,form.Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                }catch(Exception ex){MessageBox.Show(form,ex.Message,form.Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
                finally {if(!form.IsDisposed){form.UseWaitCursor=false;check.Enabled=play.Enabled=true;}}
            };
            EventHandler training=(s,e)=>{
                try {
                    form.UseWaitCursor=true;drill.Enabled=breach.Enabled=false;
                    RunDrill("--play",inputs[0].Text,inputs[1].Text,s==breach);
                    var current=TrainingProcess;
                    if(current!=null){
                        form.Hide();
                        var timer=new System.Windows.Forms.Timer{Interval=600};
                        timer.Tick+=(sender2,e2)=>{
                            if(!current.HasExited)return;
                            timer.Stop();timer.Dispose();current.Dispose();TrainingProcess=null;
                            if(!form.IsDisposed){form.Show();form.ActiveControl=play;}
                        };
                        timer.Start();
                    }
                } catch(Exception ex){MessageBox.Show(form,ex.Message,form.Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
                finally {if(!form.IsDisposed){form.UseWaitCursor=false;drill.Enabled=breach.Enabled=true;}}
            };
            drill.Click+=training;breach.Click+=training;
            check.Click+=(s,e)=>run(false);play.Click+=(s,e)=>run(true);
            form.Controls.AddRange(new Control[]{title,tag,version,section,language,choice,note,sources,link,check,play});
            form.Shown+=(s,e)=>{form.ActiveControl=play;};
            translate();
            Application.Run(form);
            return 0;
        }
    }

    static bool SafeGraphics=false;
    static string Stage=null;
    static bool Drill=false;
    static Process TrainingProcess;
    static bool Breach=false;
    static string RunDrill(string action,string ta,string reborn,bool breach) {
        var dest=Destination;var old=Stage;
        try {
            Drill=true;Breach=breach;Destination="skirmish";Stage=P.Combine(Here,breach?"breach.toml":"joint-strike.toml");Need(Stage);
            var result=Run(action,"sectors",ta,reborn);
            return action=="--check" ? result+"\n"+(breach?L("Breach drill","돌파 공격 훈련"):L("Joint strike drill","합동 공격 훈련")) : result;
        } finally { Drill=false;Breach=false;Destination=dest;Stage=old; }
    }
    static string Destination="skirmish";
    static readonly string[] Destinations={"skirmish","records","multiplayer","conquest","campaign","replays","tutorial","home"};
    [STAThread]static int Main(string[] args) {
        try {
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(),U){AutoFlush=true});
            Console.SetError(new StreamWriter(Console.OpenStandardError(),U){AutoFlush=true});
            var opts=new Dictionary<string,string>();string action=null,training=null,scale=null;
            for(int i=0;i<args.Length;i++) {
                string a=args[i];
                if(a=="--version"){Console.WriteLine("Tidefall 2.8 Combat Preview H12");return 0;}
                if(a=="--drill"||a=="--breach"){
                    if(training!=null)throw new ArgumentException("--drill | --breach");
                    training=a;continue;
                }
                if(a=="--safe-graphics"){SafeGraphics=true;continue;}
                if(a=="--adaptive"||a=="--fixed-scale"){
                    if(scale!=null&&scale!=a)throw new ArgumentException("--adaptive | --fixed-scale");
                    scale=a;FixedScale=a=="--fixed-scale";continue;
                }
                if(a=="--help"||a=="/?"){
                    Console.WriteLine("Tidefall.exe [--check | --plan | --prepare | --smoke | --play] [--mode base|sectors] [--adaptive | --fixed-scale] [--safe-graphics] [--go skirmish|records|multiplayer|conquest|campaign|replays|tutorial|home] [--ta DIR] [--reborn DIR] [--lang en|ko] [--stage FILE with --smoke] [--drill | --breach]");
                    Console.WriteLine("--plan shows the profile and selected launch options without starting a game. Fixed resolution by default. The launcher remembers your choice. Low graphics overrides it.");
                    Console.WriteLine("--plan은 게임을 열지 않고 프로필과 실행 옵션을 표시합니다. 기본값은 배율 고정이며 실행기에서 선택한 설정을 기억합니다. 낮은 그래픽에서는 자동 조절이 꺼집니다.");
                    return 0;
                }
                if(new[]{"--check","--plan","--prepare","--smoke","--play"}.Contains(a)&&action==null)action=a;
                else if(new[]{"--ta","--reborn","--mode","--lang","--stage","--go"}.Contains(a)&&i+1<args.Length&&!args[i+1].StartsWith("--"))opts.Add(a,args[++i]);
                else throw new ArgumentException(a+"  (--help)");
            }
            if(opts.ContainsKey("--go")){
                Destination=opts["--go"];
                if(!Destinations.Contains(Destination))throw new ArgumentException("--go  "+String.Join(" | ",Destinations));
            }
            RememberScale = action==null && scale==null;
            AdaptiveRequested = scale==null ? SavedScale() : scale=="--adaptive";
            string lastLanguage=P.Combine(Local,"lang.txt");
            if(!opts.ContainsKey("--lang")&&File.Exists(lastLanguage))ko=File.ReadAllText(lastLanguage,U).Trim()=="ko";
            if(opts.ContainsKey("--lang")){
                if(!new[]{"en","ko"}.Contains(opts["--lang"]))throw new ArgumentException("--lang en | ko");
                ko=opts["--lang"]=="ko";
            }
            string mode=opts.ContainsKey("--mode")?opts["--mode"]:DefaultMode();
            if(!Modes().Contains(mode))throw new ArgumentException("--mode base | sectors");
            if(opts.ContainsKey("--stage")){
                if(action!="--smoke")throw new ArgumentException("--stage requires --smoke");
                Stage=P.GetFullPath(opts["--stage"]);Need(Stage);
            }
            Func<string,string> path=kind=>opts.ContainsKey("--"+kind)?opts["--"+kind]:Locate(kind);
            string ta=path("ta"),reborn=RebornRoot(path("reborn"));
            if(training!=null){
                if(Stage!=null || opts.ContainsKey("--go")) throw new ArgumentException(training);
                Console.WriteLine(RunDrill(action??"--play",ta,reborn,training=="--breach"));return 0;
            }
            if(action==null)return Gui(mode,ta,reborn);
            Console.WriteLine(Run(action,mode,ta,reborn));return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex.Message);return 2;}
    }
}
