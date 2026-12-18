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
    static readonly string Game=P.Combine(Root,@"release\tidefall-beta.exe");
    static readonly string Content=P.Combine(Root,"content");
    static readonly string Local=P.Combine(Environment.GetEnvironmentVariable("LOCALAPPDATA")??Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Tidefall","Beta13Public");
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
                yield return P.Combine(root,"engine","TA Reborn");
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
    static bool Matches(string folder,string file,string expected) {
        try {return Has(folder,file)&&Hash(P.Combine(folder,file))==expected;}
        catch(IOException) {return false;} catch(UnauthorizedAccessException) {return false;}
    }
    static string Locate(string kind) {
        var v=Find(kind).FirstOrDefault(p=>kind=="ta"?Has(p,"totala1.hpi")&&Has(p,"totala2.hpi"):Directory.Exists(P.Combine(p??"", @"assets\reborn\maps"))&&Matches(p,"ta-reborn.exe","CC6FC40441B525E0A03B1EDF4375967832014D50449DA81E3B41B82DE0C805E6"));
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
        if(mode!="base") {
            string armada=P.Combine(Content,"armada");
            foreach(string id in new[]{"cxdeus","cxdock","axpelag","axdock"}) {
                var unit=P.Combine(armada,"units",id+".fbi");
                Need(unit);Need(P.Combine(armada,"objects3d",id+".3do"));Need(P.Combine(armada,"scripts",id+".cob"));
                if(!Regex.IsMatch(File.ReadAllText(unit,U),@"(?im)^\s*UnitName\s*=\s*"+id+@"\s*;"))
                    throw new IOException(L("Wrong unit ID","유닛 ID 불일치")+" "+unit);
            }
            foreach(var f in new[]{@"download\tidefall.tdf",@"textures\cxdeus.gaf",@"textures\tfdock.gaf",@"textures\tfnaval.gaf",@"weapons\dxcrown.tdf",@"weapons\axaurora.tdf"})
                Need(P.Combine(armada,f));
            foreach(string map in new[]{"Caldera Reach","Frostwake Strait","Vesper Sound","Ashen Caldera","Driftglass Sound","Viridian Cross","Blackwater Divide","Copper Meridian"}) {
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
        var detail=(mode=="sectors"?"Tidefall":"Original TA")+"  ·  "+(ko?"한국어":"English")+"\nTA  "+ta+"\nReborn  "+reborn;
        if(action=="--check")return L("File checks passed","파일 검사 통과")+"\n"+detail+(mode=="sectors"?L("\n8 maps · 2 flagships · 2 shipyards","\n전장 8개 · 기함 2척 · 전용 조선소 2개"):"");
        bool smoke=action=="--smoke";
        string profile=smoke?P.Combine(Local,"QA",Guid.NewGuid().ToString("N")):P.Combine(Local,Drill?"drill":mode);
        string configDir=P.Combine(profile,"TA Reborn"),config=P.Combine(configDir,"config.toml");
        Directory.CreateDirectory(configDir);
        if(mode!="base")defaults=defaults.Replace("[mods]","[mods]\nextra_dir = \"../content\"");
        if(smoke)defaults=defaults.Replace("master = 0.58","master = 0.0");
        if(!File.Exists(config))File.WriteAllText(config,defaults,U);
        string status=detail+"\n"+L("Profile","프로필")+"  "+profile;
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
        e["TIDEFALL_MESH_CACHE"]=P.Combine(Drill && !smoke ? P.Combine(Local,"sectors") : profile,@"cache\Tidefall");
        e["PATH"]=reborn+";"+e["PATH"];
        if(Drill) {
            e["TA_STAGE"]=Stage;e["TIDEFALL_DRILL"]="1";
            if(smoke)e["TIDEFALL_DRILL_CHECK"]="1";
        }
        if(!smoke){
            File.WriteAllText(P.Combine(Local,"ta.txt"),ta,U);
            File.WriteAllText(P.Combine(Local,"reborn.txt"),reborn,U);
            File.WriteAllText(P.Combine(Local,"lang.txt"),ko?"ko":"en",U);
            using(var proc=Process.Start(start)) {
                if(proc==null)throw new IOException(L("Unable to start the game.","게임을 열지 못했습니다."));
            }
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
        foreach(var sub in new[]{"","TA Reborn",@"TA Reborn\TA Reborn",@"TA-Reborn-1.1.4-windows-x64\TA Reborn"}) {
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
    const string Zip="https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip";
    static int Gui(string mode,string ta,string reborn) {
        Application.EnableVisualStyles();
        using(var form=new Form()) {
            var bg=System.Drawing.Color.FromArgb(17,24,32);
            var panel=System.Drawing.Color.FromArgb(32,45,57);
            var mid=System.Drawing.Color.FromArgb(54,74,89);
            var ink=System.Drawing.Color.FromArgb(227,235,242);
            var soft=System.Drawing.Color.FromArgb(162,185,201);
            var gold=System.Drawing.Color.FromArgb(238,192,110);
            var dark=System.Drawing.Color.FromArgb(25,28,30);
            form.Text="Tidefall   ·   Beta 1.3";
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
            var title=label(25,13,228,48);title.Font=new System.Drawing.Font("Segoe UI",21f,System.Drawing.FontStyle.Bold);
            title.Text="T I D E F A L L"; title.ForeColor=ink;
            var tag=label(245,21,140,36);tag.Text="BETA 1.3";tag.ForeColor=gold;
            var language=combo(586,25,130);
            language.Items.AddRange(new object[]{"English","한국어"});language.SelectedIndex=ko?1:0;
            var choice=combo(28,97,688);
            var version=label(27,65,552,28);
            var section=label(27,137,511,27);
            var destinations=new Button[Destinations.Length];
            int selected=Array.IndexOf(Destinations,Destination);
            var note=label(28,249,687,38);
            var sources=label(27,296,510,26);
            var options=Modes();var paths=new[]{ta,reborn};
            var labels=new[]{"Total Annihilation","TA Reborn 1.1.4"};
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
            var link=new LinkLabel{Left=28,Top=414,Width=435,Height=31,LinkColor=soft,ActiveLinkColor=gold};
            link.LinkClicked+=(s,e)=>{try {Clipboard.SetText(Zip);link.Text=L("Address copied.","주소를 복사했습니다.");}catch{MessageBox.Show(form,Zip);}};
            var low=new CheckBox{Left=170,Top=469,Width=269,Height=36,ForeColor=ink,Checked=SafeGraphics};
            low.CheckedChanged+=(s,e)=>{SafeGraphics=low.Checked;};
            form.Controls.Add(low);
            var drill=button(478,408,238);drill.ForeColor=gold;
            form.Controls.Add(drill);
            var check=button(28,470,122);var play=button(451,463,265);
            play.Height=53;play.BackColor=gold;play.ForeColor=dark;play.Font=new System.Drawing.Font(form.Font,System.Drawing.FontStyle.Bold);
            play.FlatAppearance.BorderSize=0;play.FlatAppearance.MouseOverBackColor=System.Drawing.Color.FromArgb(255,213,143);
            form.AcceptButton=play;
            Action refresh=()=>{

                var details=ko?new[]{
                    "맵과 상대를 직접 선택합니다. 최근에 사용한 전장과 규칙이 유지됩니다.",
                    "선택한 구성의 저장 목록을 엽니다. 원본과 타이드폴은 별도로 저장됩니다.",
                    "같은 베타 버전과 게임 구성을 사용하는 친구와 방을 만들거나 참가합니다.",
                    "전장 사이에서 영토를 확보하고 다음 공략 지역을 선택합니다.",
                    "설치된 원작의 캠페인을 선택합니다. 미션은 보유 자료에 따라 다릅니다.",
                    "이 구성으로 기록한 경기를 다시 봅니다.",
                    "커맨더의 기본 조작과 기지 건설부터 익힙니다.",
                    "게임의 메인 메뉴로 이동합니다."
                }:new[]{
                    "Choose a map and opponents. Your last setup is remembered.",
                    "Browse saves for this configuration. Original and Tidefall profiles are separate.",
                    "Create or join a lobby with friends on the same beta build and configuration.",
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
                    L("Tidefall   ·   Eight new maps, flagships and shipyards","타이드폴   ·   신규 전장 8개, 양 진영 기함과 전용 조선소")});
                choice.SelectedIndex=prev>=0?prev:Array.IndexOf(options,mode);
                string[] names=ko?new[]{"스커미시","저장 불러오기","협동 · 대전","정복전","캠페인","리플레이","훈련","메인 메뉴"}
                   :new[]{"Skirmish","Load game","Co-op / Versus","Conquest","Campaign","Replays","Tutorial","Main menu"};
                for(int i=0;i<names.Length;i++)destinations[i].Text=names[i];
                foreach(var b in buttons)b.Text=L("Browse…","찾기…");
                link.Text=L("Copy the TA Reborn 1.1.4 download link","TA Reborn 1.1.4 다운로드 주소 복사");
                low.Text=L("Low graphics for this session","이번에만 낮은 그래픽으로 실행");
                drill.Text=L("Joint strike drill","합동 공격 훈련");
                drill.AccessibleDescription=L("Command tanks, gunships and a destroyer. Offline.", "전차와 건십, 구축함을 지휘하는 1인 훈련입니다.");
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
            drill.Click+=(s,e)=>{
                try {
                    form.UseWaitCursor=true;drill.Enabled=false;
                    RunDrill("--play",inputs[0].Text,inputs[1].Text);form.Close();
                } catch(Exception ex){MessageBox.Show(form,ex.Message,form.Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
                finally {if(!form.IsDisposed){form.UseWaitCursor=false;drill.Enabled=true;}}
            };
            check.Click+=(s,e)=>run(false);play.Click+=(s,e)=>run(true);
            form.Controls.AddRange(new Control[]{title,tag,version,section,language,choice,note,sources,link,check,play});
            form.Shown+=(s,e)=>{form.ActiveControl=play;};
            translate();Application.Run(form);return 0;
        }
    }

    static bool SafeGraphics=false;
    static string Stage=null;
    static bool Drill=false;
    static string RunDrill(string action,string ta,string reborn) {
        var dest=Destination;var old=Stage;
        try {
            Drill=true;Destination="skirmish";Stage=P.Combine(Here,"joint-strike.toml");Need(Stage);
            return Run(action,"sectors",ta,reborn);
        } finally { Drill=false;Destination=dest;Stage=old; }
    }
    static string Destination="skirmish";
    static readonly string[] Destinations={"skirmish","records","multiplayer","conquest","campaign","replays","tutorial","home"};
    [STAThread]static int Main(string[] args) {
        try {
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(),U){AutoFlush=true});
            Console.SetError(new StreamWriter(Console.OpenStandardError(),U){AutoFlush=true});
            var opts=new Dictionary<string,string>();string action=null;
            for(int i=0;i<args.Length;i++) {
                string a=args[i];
                if(a=="--drill"){Drill=true;continue;}
                if(a=="--safe-graphics"){SafeGraphics=true;continue;}
                if(a=="--help"||a=="/?"){
                    Console.WriteLine("Tidefall.exe [--check | --prepare | --smoke | --play] [--mode base|sectors] [--safe-graphics] [--go skirmish|records|multiplayer|conquest|campaign|replays|tutorial|home] [--ta DIR] [--reborn DIR] [--lang en|ko] [--stage FILE with --smoke] [--drill]");
                    return 0;
                }
                if(new[]{"--check","--prepare","--smoke","--play"}.Contains(a)&&action==null)action=a;
                else if(new[]{"--ta","--reborn","--mode","--lang","--stage","--go"}.Contains(a)&&i+1<args.Length&&!args[i+1].StartsWith("--"))opts.Add(a,args[++i]);
                else throw new ArgumentException(a+"  (--help)");
            }
            if(opts.ContainsKey("--go")){
                Destination=opts["--go"];
                if(!Destinations.Contains(Destination))throw new ArgumentException("--go  "+String.Join(" | ",Destinations));
            }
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
            if(Drill){
                if(Stage!=null || opts.ContainsKey("--go")) throw new ArgumentException("--drill");
                Console.WriteLine(RunDrill(action??"--play",ta,reborn));return 0;
            }
            if(action==null)return Gui(mode,ta,reborn);
            Console.WriteLine(Run(action,mode,ta,reborn));return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex.Message);return 2;}
    }
}
