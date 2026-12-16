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

static class Tidefall {
    static readonly string Here=AppDomain.CurrentDomain.BaseDirectory;
    static readonly string Root=Directory.GetParent(Here.TrimEnd('\\')).FullName;
    static readonly string Game=P.Combine(Root,@"release\tidefall-review.exe");
    static readonly string Content=P.Combine(Root,"content");
    static readonly string Local=P.Combine(Environment.GetEnvironmentVariable("LOCALAPPDATA")??Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Tidefall","Preview5");
    static readonly UTF8Encoding U=new UTF8Encoding(false);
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
                yield return P.Combine(root,@"TA Reborn\TA Reborn");
                yield return P.Combine(root,@"TA-Reborn-1.1.4-windows-x64\TA Reborn");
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
    static string Locate(string kind) {
        var v=Find(kind).FirstOrDefault(p=>kind=="ta"?Has(p,"totala1.hpi")&&Has(p,"totala2.hpi"):Has(p,"ta-reborn.exe")&&Directory.Exists(P.Combine(p,@"assets\reborn")));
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
           Hash(P.Combine(reborn,"ta-reborn.exe"))!="CC6FC40441B525E0A03B1EDF4375967832014D50449DA81E3B41B82DE0C805E6")
            throw new IOException(L("Select the official Windows x64 1.1.4 ZIP extracted folder.","공식 Windows x64 1.1.4 ZIP을 압축 해제한 폴더를 선택하세요."));
        if(!Directory.Exists(P.Combine(reborn,@"assets\reborn\maps")) || !Directory.EnumerateFiles(P.Combine(reborn,@"assets\reborn\maps"),"*.tnt").Any())
            throw new IOException(L("Missing TA Reborn assets","TA Reborn 자료가 없습니다")+" "+reborn);
        Need(Game);Need(P.Combine(Root,@"release\lang\ko.toml"));Need(P.Combine(Here,"defaults.toml"));
        string defaults=File.ReadAllText(P.Combine(Here,"defaults.toml"),U).Replace("@LANG@",ko?"ko":"en").Replace("@MODS@",String.Join(",",mods.Select(Quote)));
        foreach(string id in mods) {
            var dir=P.Combine(Content,id);var mf=P.Combine(dir,"mod.toml");Need(mf);
            if(!Regex.IsMatch(File.ReadAllText(mf,U),"(?m)^\\s*id\\s*=\\s*\""+id+"\"\\s*$")) throw new IOException(L("Wrong mod ID","모드 ID 불일치")+" "+mf);
            foreach(var file in Files(dir))Need(file);
        }
        if(mode=="sectors") {
            string armada=P.Combine(Content,"armada");
            foreach(string id in new[]{"cxdeus","cxdock","axpelag","axdock"}) {
                var unit=P.Combine(armada,"units",id+".fbi");
                Need(unit);Need(P.Combine(armada,"objects3d",id+".3do"));Need(P.Combine(armada,"scripts",id+".cob"));
                if(!Regex.IsMatch(File.ReadAllText(unit,U),@"(?im)^\s*UnitName\s*=\s*"+id+@"\s*;"))
                    throw new IOException(L("Wrong unit ID","유닛 ID 불일치")+" "+unit);
            }
            foreach(var f in new[]{@"download\tidefall.tdf",@"textures\cxdeus.gaf",@"textures\tfdock.gaf",@"textures\tfnaval.gaf",@"weapons\dxcrown.tdf",@"weapons\axaurora.tdf"})
                Need(P.Combine(armada,f));
            foreach(string map in new[]{"Caldera Reach","Frostwake Strait","Vesper Sound","Ashen Caldera","Driftglass Sound","Viridian Cross"}) {
                string path=P.Combine(Content,@"sectors\maps",map);
                Need(path+".ota");Need(path+".tnt");
                if(!Regex.IsMatch(File.ReadAllText(path+".ota",U),@"(?im)^\s*missionname\s*=\s*"+Regex.Escape(map)+@"\s*;"))
                    throw new IOException(L("Map name mismatch","전장 이름 불일치")+" "+map);
                using(var reader=new BinaryReader(File.OpenRead(path+".tnt"))) {
                    if(reader.BaseStream.Length<1280L*1280 ||reader.ReadUInt32()!=8192||reader.ReadUInt32()!=1280||reader.ReadUInt32()!=1280)
                        throw new IOException(L("Invalid 40 × 40 map","40 × 40 전장 자료를 확인해 주세요")+" "+map);
                }
            }
        }
        var detail=(mode=="sectors"?"Tidefall":mode)+"  ·  "+(ko?"한국어":"English")+"\nTA  "+ta+"\nReborn  "+reborn;
        if(action=="--check")return L("File checks passed","파일 검사 통과")+"\n"+detail+(mode=="sectors"?L("\n6 maps · 2 flagships · 2 shipyards","\n전장 6개 · 기함 2척 · 전용 조선소 2개"):"");
        bool smoke=action=="--smoke";
        string profile=smoke?P.Combine(Local,"QA",Guid.NewGuid().ToString("N")):P.Combine(Local,mode);
        string configDir=P.Combine(profile,"TA Reborn"),config=P.Combine(configDir,"config.toml");
        Directory.CreateDirectory(configDir);
        if(mode=="sectors")defaults=defaults.Replace("[mods]","[mods]\nextra_dir = \"../content\"");
        if(!File.Exists(config))File.WriteAllText(config,defaults,U);
        string status=detail+"\n"+L("Profile","프로필")+"  "+profile;
        if(action=="--prepare")return L("Profile prepared","프로필 준비 완료")+"\n"+status;
        string firstMap=mode=="sectors"?"Caldera Reach":"Painted Desert";
        var start=new ProcessStartInfo(Game,"--game-dir "+Quote(ta)+" --skip-intro"+(Stage==null?" --skirmish-map "+Quote(firstMap):" --demo stage")+(mode=="base"?" --no-mods":""));
        start.UseShellExecute=false;
        start.WorkingDirectory=P.GetDirectoryName(Game);
        var e=start.EnvironmentVariables;
        foreach(var key in e.Keys.Cast<string>().Where(k=>k.StartsWith("TA_",StringComparison.OrdinalIgnoreCase)||k.StartsWith("TIDEFALL_",StringComparison.OrdinalIgnoreCase)).ToArray())e.Remove(key);
        e["APPDATA"]=profile;e["LOCALAPPDATA"]=P.Combine(profile,"cache");
        e["TA_REBORN_ASSETS"]=P.Combine(reborn,@"assets\reborn");
        // The engine reads TA_LANG before config.gameplay.language. Saves stay visible across languages.
        e["TA_LANG"]=ko?"ko":"en";e["TA_PICTURES"]=P.Combine(profile,"Pictures");e["TA_VIDEOS"]=P.Combine(profile,"Videos");
        e["TA_PORTRAITS"]="1";e["TIDEFALL_UI"]="1";e["TIDEFALL_MESH"]="1";e["RAYON_NUM_THREADS"]="4";
        e["TIDEFALL_MESH_CACHE"]=P.Combine(profile,@"cache\Tidefall");
        e["PATH"]=reborn+";"+e["PATH"];
        if(!smoke){
            File.WriteAllText(P.Combine(Local,"ta.txt"),ta,U);
            File.WriteAllText(P.Combine(Local,"reborn.txt"),reborn,U);
            File.WriteAllText(P.Combine(Local,"lang.txt"),ko?"ko":"en",U);
            Process.Start(start);return status;
        }
        string shot=P.Combine(profile,"lobby.png"),log=P.Combine(profile,"lobby.log");
        start.Arguments+=" --frames 75 --screenshot "+Quote(shot);
        start.RedirectStandardOutput=start.RedirectStandardError=true;start.CreateNoWindow=true;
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
        foreach(var sub in new[]{"","TA Reborn",@"TA Reborn\TA Reborn",@"TA-Reborn-1.1.4-windows-x64\TA Reborn"}) {
            string folder=P.Combine(path,sub);
            if(Has(folder,"ta-reborn.exe"))return folder;
        }
        return path;
    }
    static string DefaultMode() {return "sectors";}
    const string Zip="https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip";
    static int Gui(string mode,string ta,string reborn) {
        Console.WriteLine("Tidefall  /  Public Preview 5");
        Console.WriteLine(L("Use the setup window to verify files or start a skirmish.","설정 창에서 파일을 확인하거나 스커미시를 시작하세요."));
        Application.EnableVisualStyles();
        using(var form=new Form()) {
            form.Text="Tidefall   ·   Public Preview 5";
            form.Font=System.Drawing.SystemFonts.MessageBoxFont;
            form.StartPosition=FormStartPosition.CenterScreen;
            form.MaximizeBox=false;form.FormBorderStyle=FormBorderStyle.FixedDialog;
            form.AutoScaleMode=AutoScaleMode.Dpi;form.AutoScaleDimensions=new System.Drawing.SizeF(96,96);
            form.ClientSize=new System.Drawing.Size(650,336);
            var title=new Label{Left=20,Top=19,Width=490,Height=34};
            var language=new ComboBox{Left=520,Top=15,Width=108,DropDownStyle=ComboBoxStyle.DropDownList};
            language.Items.AddRange(new object[]{"English","한국어"});language.SelectedIndex=ko?1:0;
            var choice=new ComboBox{Left=20,Top=51,Width=608,DropDownStyle=ComboBoxStyle.DropDownList};
            var options=new[]{"base","sectors"};var paths=new[]{ta,reborn};
            var labels=new[]{"Total Annihilation","TA Reborn 1.1.4"};
            var inputs=new TextBox[2];var buttons=new Button[2];var names=new Label[2];
            for(int i=0;i<2;i++) {
                int n=i,y=92+i*43;
                names[i]=new Label{Text=labels[i],Left=20,Top=y+4,Width=148};
                inputs[i]=new TextBox{Text=paths[i],Left=170,Top=y,Width=366};
                buttons[i]=new Button{Left=544,Top=y-2,Width=85,Height=28};
                buttons[i].Click+=(s,e)=>{
                    using(var dlg=new FolderBrowserDialog{Description=labels[n],ShowNewFolderButton=false,SelectedPath=inputs[n].Text})
                        if(dlg.ShowDialog(form)==DialogResult.OK)inputs[n].Text=n==1?RebornRoot(dlg.SelectedPath):dlg.SelectedPath;
                };
                form.Controls.AddRange(new Control[]{names[i],inputs[i],buttons[i]});
            }
            var help=new Label{Left=20,Top=184,Width=610,Height=45};
            var link=new LinkLabel{Left=20,Top=238,Width=606,Height=31};
            link.LinkClicked+=(s,e)=>{try {Clipboard.SetText(Zip);link.Text=L("Copied. Paste the link in your browser.","주소를 복사했습니다. 브라우저 주소창에 붙여넣으세요.");}catch{MessageBox.Show(form,Zip);}};
            var check=new Button{Left=354,Top=282,Width=128,Height=35};
            var play=new Button{Left=492,Top=282,Width=137,Height=35};
            Action refresh=()=>{
                help.Text=
                    L("Use the TA folder containing totala1.hpi and totala2.hpi. Extract TA Reborn once and select its folder.","totala1.hpi와 totala2.hpi가 있는 원본 게임 폴더를 선택하세요. TA Reborn은 한 번만 압축을 풀어 해당 폴더를 지정하세요.");
            };
            Action translate=()=>{
                ko=language.SelectedIndex==1;
                int prev=choice.SelectedIndex;
                title.Text=L("Choose a skirmish setup and locate your games.","스커미시 구성을 고르고 설치 폴더를 확인하세요.");
                choice.Items.Clear();
                choice.Items.AddRange(new object[]{L("Original TA   ·   No add-ons","TA 원본   ·   추가 모드 없음"),
                    L("Tidefall   ·   Six new maps, flagships and shipyards","타이드폴   ·   신규 전장 6개, 양 진영 기함과 전용 조선소")});
                choice.SelectedIndex=prev>=0?prev:Array.IndexOf(options,mode);
                foreach(var b in buttons)b.Text=L("Browse…","찾기…");
                link.Text=L("Copy the official TA Reborn 1.1.4 download link (GitHub ZIP, Windows x64)","TA Reborn 1.1.4 Windows x64 다운로드 주소 복사 (공식 GitHub ZIP)");
                check.Text=L("Verify files","파일 검사");play.Text=L("Play","게임 시작");refresh();
            };
            choice.SelectedIndexChanged+=(s,e)=>refresh();language.SelectedIndexChanged+=(s,e)=>translate();
            Action<bool> run=start=>{
                try {
                    form.UseWaitCursor=true;check.Enabled=play.Enabled=false;
                    var info=Run(start?"--play":"--check",options[choice.SelectedIndex],inputs[0].Text,inputs[1].Text);
                    if(start)form.Close();else MessageBox.Show(form,info,form.Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                }catch(Exception ex){MessageBox.Show(form,ex.Message,form.Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
                finally {if(!form.IsDisposed){form.UseWaitCursor=false;check.Enabled=play.Enabled=true;}}
            };
            check.Click+=(s,e)=>run(false);play.Click+=(s,e)=>run(true);
            form.Controls.AddRange(new Control[]{title,language,choice,help,link,check,play});
            translate();Application.Run(form);return 0;
        }
    }
    static string Stage=null;
    [STAThread]static int Main(string[] args) {
        try {
            Console.OutputEncoding=U;
            var opts=new Dictionary<string,string>();string action=null;
            for(int i=0;i<args.Length;i++) {
                string a=args[i];
                if(a=="--help"||a=="/?"){
                    Console.WriteLine("Tidefall.exe [--check | --prepare | --smoke | --play] [--mode base|sectors] [--ta DIR] [--reborn DIR] [--lang en|ko] [--stage FILE with --smoke]");
                    return 0;
                }
                if(new[]{"--check","--prepare","--smoke","--play"}.Contains(a)&&action==null)action=a;
                else if(new[]{"--ta","--reborn","--mode","--lang","--stage"}.Contains(a)&&i+1<args.Length&&!args[i+1].StartsWith("--"))opts.Add(a,args[++i]);
                else throw new ArgumentException(a+"  (--help)");
            }
            string lastLanguage=P.Combine(Local,"lang.txt");
            if(!opts.ContainsKey("--lang")&&File.Exists(lastLanguage))ko=File.ReadAllText(lastLanguage,U).Trim()=="ko";
            if(opts.ContainsKey("--lang")){
                if(!new[]{"en","ko"}.Contains(opts["--lang"]))throw new ArgumentException("--lang en | ko");
                ko=opts["--lang"]=="ko";
            }
            string mode=opts.ContainsKey("--mode")?opts["--mode"]:DefaultMode();
            if(!new[]{"sectors","base"}.Contains(mode))throw new ArgumentException("--mode base | sectors");
            if(opts.ContainsKey("--stage")){
                if(action!="--smoke")throw new ArgumentException("--stage requires --smoke");
                Stage=P.GetFullPath(opts["--stage"]);Need(Stage);
            }
            Func<string,string> path=kind=>opts.ContainsKey("--"+kind)?opts["--"+kind]:Locate(kind);
            string ta=path("ta"),reborn=RebornRoot(path("reborn"));
            if(action==null)return Gui(mode,ta,reborn);
            Console.WriteLine(Run(action,mode,ta,reborn));return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex.Message);return 2;}
    }
}
