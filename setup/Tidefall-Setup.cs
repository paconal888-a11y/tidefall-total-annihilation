// SPDX-License-Identifier: GPL-3.0-or-later
// Windows x64 / .NET Framework 4.8 / C# 5. See build.cmd.
// This helper never runs either package or changes the player's settings.
using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using P = System.IO.Path;

[assembly: AssemblyTitle("Tidefall Setup")]
[assembly: AssemblyDescription("Tidefall 2.8H12 and TA Reborn 1.1.6")]
[assembly: AssemblyProduct("Tidefall")]
[assembly: AssemblyVersion("2.8.12.0")]
[assembly: AssemblyInformationalVersion("2.8.0-h12")]

static class Setup {
    public static bool Korean = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ko";
    public static string T(string en, string ko) { return Korean ? ko : en; }
    public static readonly string DefaultFolder = P.Combine(Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Tidefall\Install\Public28H12");
    public static readonly string Here = AppDomain.CurrentDomain.BaseDirectory;
    public const string Launcher = @"Tidefall\launch\Tidefall.exe";

    sealed class Package {
        public readonly string Name, FileName, Url, Hash;
        public readonly long Bytes, Expanded;
        public Package(string name, string prefix, string fileName, long bytes, long expanded, string hash) {
            Name = name; FileName = fileName; Url = prefix + fileName;
            Bytes = bytes; Expanded = expanded; Hash = hash;
        }
    }
    static readonly Package[] Packages = {
        new Package("Tidefall 2.8H12",
            "https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/",
            "Tidefall-2.8H12-Windows-x64.zip", 191080625, 562083870,
            "fd6c4fc5ed9868b8170420c2cb19bb53b45095cf610f09844e42f1d22b9c67ea"),
        new Package("TA Reborn 1.1.6",
            "https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.6/",
            "TA-Reborn-1.1.6-windows-x64.zip", 317084209, 699972797,
            "8673f2ab8b2748e7554e1211cfe3c8b106073af99245b85d78f903087589bc95")
    };

    public static string Sources(string folder) {
        string lines = "";
        foreach (var p in Packages) {
            bool local = File.Exists(P.Combine(folder, p.FileName));
            lines += p.Name + "    " + (local ? T("Local ZIP", "로컬 ZIP") :
                String.Format("GitHub   {0:0.0} MiB", p.Bytes / 1048576.0)) + "\n";
        }
        return lines.TrimEnd();
    }
    static Exception Damaged(Package p) {
        return new InvalidDataException(T("Wrong or damaged ZIP. Download a fresh copy of ", "버전이 다르거나 ZIP이 손상됐습니다. 다시 받을 파일은 ") + p.FileName);
    }
    static string Destination(string folder) {
        if (String.IsNullOrWhiteSpace(folder) || !P.IsPathRooted(folder))
            throw new IOException(T("Enter a full path to a new folder.", "새 폴더의 전체 경로를 입력하세요."));
        string full = P.GetFullPath(folder).TrimEnd('\\');
        if (full.Length < 4 || full.Length > 150 || full[1] != ':' || full[2] != '\\' ||
            new DriveInfo(full.Substring(0,3)).DriveType != DriveType.Fixed)
            throw new IOException(T("Choose a local disk and a shorter folder path.", "로컬 디스크의 짧은 경로를 지정하세요."));
        if (Directory.Exists(full) || File.Exists(full))
            throw new IOException(T("This path already exists. Choose a new folder to keep your existing files.", "이미 있는 경로입니다. 기존 파일 보호를 위해 새 폴더를 지정하세요."));
        return full;
    }

    // Handle HTTPS redirects explicitly. No shell, browser, account or token is needed.
    static void Fetch(Package p, string zip, Action<long> update, CancellationToken stop) {
        var url = new Uri(p.Url);
        for (int hops=0; hops<6; ++hops) {
            stop.ThrowIfCancellationRequested();
            if (url.Scheme != "https" || !url.IsDefaultPort || url.UserInfo.Length != 0 ||
                !(url.Host == "github.com" || url.Host.EndsWith(".githubusercontent.com", StringComparison.OrdinalIgnoreCase)))
                throw new IOException(T("Unexpected download host.", "예상하지 않은 다운로드 주소입니다."));
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.AllowAutoRedirect = false;
            request.UserAgent = "Tidefall-Setup/2.8.12.0";
            request.Timeout = 120000;
            request.ReadWriteTimeout = 120000;
            using (stop.Register(request.Abort))
            using (var response = (HttpWebResponse)request.GetResponse()) {
                int code = (int)response.StatusCode;
                if (code == 301 || code == 302 || code == 303 || code == 307 || code == 308) {
                    url = new Uri(url, response.Headers["Location"]);
                    continue;
                }
                if (code != 200 || (response.ContentLength >= 0 && response.ContentLength != p.Bytes))
                    throw Damaged(p);
                using (var input = response.GetResponseStream())
                using (var file = new FileStream(zip, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                    var block = new byte[131072];
                    int n; long written = 0;
                    while ((n=input.Read(block,0,block.Length)) > 0) {
                        stop.ThrowIfCancellationRequested();
                        written += n;
                        if (written > p.Bytes) throw Damaged(p);
                        file.Write(block,0,n);
                        update(written);
                    }
                    if (written != p.Bytes) throw Damaged(p);
                    return;
                }
            }
        }
        throw new IOException(T("Too many redirects.", "다운로드 주소가 너무 많이 바뀌었습니다."));
    }

    // Hash and extract using one read-only handle. Nothing gets extracted before validation.
    static void Unpack(Package p, string zip, string stage, Action<long> verify, Action<long> extract, CancellationToken stop) {
        var block = new byte[131072];
        int n;
        verify(0);
        using (var input = File.OpenRead(zip)) {
            if (input.Length != p.Bytes) throw Damaged(p);
            using (var sha = SHA256.Create()) {
                while ((n=input.Read(block,0,block.Length)) > 0) {
                    stop.ThrowIfCancellationRequested();
                    sha.TransformBlock(block,0,n,block,0);
                    verify(input.Position);
                }
                sha.TransformFinalBlock(block,0,0);
                var actual = BitConverter.ToString(sha.Hash).Replace("-","");
                if (!actual.Equals(p.Hash,StringComparison.OrdinalIgnoreCase)) throw Damaged(p);
            }
            input.Position = 0;
            extract(0);
            long written = 0;
            using (var archive = new ZipArchive(input, ZipArchiveMode.Read)) {
                foreach (var entry in archive.Entries) {
                    stop.ThrowIfCancellationRequested();
                    var path = P.GetFullPath(P.Combine(stage,entry.FullName));
                    if (!path.StartsWith(stage + "\\",StringComparison.OrdinalIgnoreCase) || entry.FullName.Contains(":"))
                        throw Damaged(p);
                    if (entry.Name.Length == 0) { Directory.CreateDirectory(path); continue; }
                    Directory.CreateDirectory(P.GetDirectoryName(path));
                    using (var source = entry.Open())
                    using (var dest = new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                        while ((n=source.Read(block,0,block.Length)) > 0) {
                            stop.ThrowIfCancellationRequested();
                            written += n;
                            if (written > p.Expanded) throw Damaged(p);
                            dest.Write(block,0,n);
                            extract(written);
                        }
                    }
                }
            }
            if (written != p.Expanded) throw Damaged(p);
        }
    }

    // The launcher already looks for TA Reborn in its parent's parent. Keep both releases
    // intact and install them as siblings. Only the final atomic rename publishes the files.
    public static string Install(string folder, string zips, bool offline, Action<int,string> report, CancellationToken stop) {
        string target = Destination(folder), parent = P.GetDirectoryName(target);
        string name = "tf-" + Guid.NewGuid().ToString("N");
        string work = P.Combine(parent,name), stage = P.Combine(work,"files");
        long total = 0, done = 0;
        foreach (var p in Packages) {
            total += p.Bytes + p.Expanded;
            if (!File.Exists(P.Combine(zips,p.FileName))) {
                if (offline) throw new FileNotFoundException(T("Missing local ZIP ", "로컬 ZIP이 없습니다 ") + p.FileName);
                total += p.Bytes;
            }
        }
        if (new DriveInfo(P.GetPathRoot(target)).AvailableFreeSpace < 2048L*1024*1024)
            throw new IOException(T("Free 2 GiB on the selected disk first.", "선택한 디스크에 여유 공간 2 GiB를 확보하세요."));
        stop.ThrowIfCancellationRequested();
        if (Directory.Exists(work) || File.Exists(work)) throw new IOException(work);
        Directory.CreateDirectory(work);
        try {
            foreach (var p in Packages) {
                stop.ThrowIfCancellationRequested();
                string zip = P.Combine(zips,p.FileName);
                bool local = File.Exists(zip);
                if (!local) {
                    if (offline) throw new FileNotFoundException(p.FileName);
                    zip = P.Combine(work,p.FileName);
                    string label = T("Downloading ", "다운로드 중  ") + p.Name;
                    report((int)(done*999/total),label);
                    try { Fetch(p, zip, n=>report((int)((done+n)*999/total),label), stop); }
                    catch (WebException ex) {
                        stop.ThrowIfCancellationRequested();
                        var reply = ex.Response as HttpWebResponse;
                        if (reply == null || reply.StatusCode != HttpStatusCode.NotFound) throw;
                        throw new IOException(p.FileName + T(" is no longer available at this address. Get the current setup helper from ", " 파일의 배포 주소가 만료되었습니다. 최신 설치 도우미를 받으세요. ") + "https://paconal888-a11y.github.io/tidefall-total-annihilation/#install");
                    }
                    done += p.Bytes;
                }
                Unpack(p, zip, stage,
                    n=>report((int)((done+n)*999/total),"SHA-256  ·  " + p.Name),
                    n=>report((int)((done+p.Bytes+n)*999/total),T("Extracting ", "압축 해제 중  ") + p.Name), stop);
                done += p.Bytes+p.Expanded;
                if (!local) File.Delete(zip);
            }
            foreach (var path in new[]{Launcher,@"Tidefall\release\tidefall-beta.exe",@"TA Reborn\ta-reborn.exe"})
                if (!File.Exists(P.Combine(stage,path))) throw new FileNotFoundException(path);
            stop.ThrowIfCancellationRequested();
            // Never rename into an existing path, even if another process created it mid-install.
            Directory.Move(stage,target);
        } finally {
            string actual = P.GetFullPath(work);
            if (P.GetDirectoryName(actual) == parent && P.GetFileName(actual) == name && Directory.Exists(actual) &&
                (File.GetAttributes(actual) & FileAttributes.ReparsePoint) == 0)
                Directory.Delete(actual,true);
        }
        report(1000,T("Installed","설치 완료"));
        return P.Combine(target,Launcher);
    }

    [STAThread]
    static int Main(string[] args) {
        // The in-box C# 5 compiler otherwise targets legacy framework protocol defaults.
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        if (args.Length == 0) {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SetupWindow());
            return 0;
        }
        const string help = "Tidefall-Setup.exe --install [--destination DIR] [--zip-dir DIR] [--offline] [--lang en|ko]";
        try {
            // A GUI process has no console code page. Keep redirected logs readable.
            var utf8 = new System.Text.UTF8Encoding(false);
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(),utf8){AutoFlush=true});
            Console.SetError(new StreamWriter(Console.OpenStandardError(),utf8){AutoFlush=true});
            string target = DefaultFolder, zips = Here;
            bool offline = false, install = false;
            for (int i=0; i<args.Length; i++) {
                string a = args[i];
                if (a=="--help") { Console.WriteLine(help); return 0; }
                if (a=="--install") install=true;
                else if (a=="--offline") offline=true;
                else if (a=="--destination" && i+1<args.Length) target=args[++i];
                else if (a=="--zip-dir" && i+1<args.Length) zips=P.GetFullPath(args[++i]);
                else if (a=="--lang" && i+1<args.Length && (args[i+1]=="ko" || args[i+1]=="en")) Korean=args[++i]=="ko";
                else throw new ArgumentException(help);
            }
            if (!install) throw new ArgumentException(help);
            string last = "";
            string launcher = Install(target,zips,offline,(n,msg)=>{
                if (last!=msg) { Console.WriteLine("{0}%  {1}",n/10,msg); last=msg; }
            },CancellationToken.None);
            Console.WriteLine(launcher);
            return 0;
        } catch (Exception ex) {
            Console.Error.WriteLine(ex.Message);
            return 2;
        }
    }
}

sealed class SetupWindow : Form {
    readonly Label title = new Label(), intro = new Label(), packages = new Label(), caption = new Label(), status = new Label(), help = new Label();
    readonly ComboBox language = new ComboBox();
    readonly TextBox path = new TextBox();
    readonly Button browse = new Button(), start = new Button(), close = new Button();
    readonly ProgressBar progress = new ProgressBar();
    CancellationTokenSource cancel;
    string launcher;
    static string T(string en, string ko) { return Setup.T(en,ko); }

    public SetupWindow() {
        Text = "Tidefall   /   2.8H12";
        Font = SystemFonts.MessageBoxFont;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96,96);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(654,422);
        ShowIcon = false;
        BackColor = Color.FromArgb(249,249,246);
        ForeColor = Color.FromArgb(34,39,40);
        var banner = new Panel{BackColor=Color.FromArgb(20,24,25)};
        banner.SetBounds(0,0,654,64);
        banner.Paint += (s,e)=>{
            using (var gold = new SolidBrush(Color.FromArgb(238,194,113))) {
                float scale = banner.Height/64f;
                e.Graphics.ScaleTransform(scale,scale);
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillPolygon(gold,new[]{new Point(26,20),new Point(59,20),new Point(55,26),new Point(30,26)});
                e.Graphics.FillPolygon(gold,new[]{new Point(32,30),new Point(53,30),new Point(49,36),new Point(36,36)});
                e.Graphics.FillPolygon(gold,new[]{new Point(38,40),new Point(47,40),new Point(43,46)});
            }
        };
        title.SetBounds(72,15,414,39);
        title.BackColor = banner.BackColor;
        title.ForeColor = BackColor;
        title.Font = new Font(Font.FontFamily,17,FontStyle.Bold);
        language.SetBounds(509,21,120,28);
        language.DropDownStyle = ComboBoxStyle.DropDownList;
        language.Items.AddRange(new object[]{"English","한국어"});
        language.SelectedIndex = Setup.Korean ? 1 : 0;
        language.SelectedIndexChanged += (s,e)=>{Setup.Korean=language.SelectedIndex==1; Translate();};
        intro.SetBounds(26,82,603,42);
        packages.SetBounds(26,127,603,46);
        packages.Font = new Font(Font,FontStyle.Bold);
        caption.SetBounds(26,180,600,23);
        path.SetBounds(26,205,483,27);
        path.Text = Setup.DefaultFolder;
        browse.SetBounds(516,202,113,30);
        status.SetBounds(26,251,603,24);
        progress.SetBounds(26,276,603,12);
        progress.Maximum=1000;
        help.SetBounds(26,304,603,54);
        start.SetBounds(476,366,153,36);
        start.BackColor = Color.FromArgb(40,50,54);
        start.ForeColor = Color.White;
        start.FlatStyle = FlatStyle.Flat;
        start.FlatAppearance.BorderSize = 0;
        close.SetBounds(348,366,117,36);
        Controls.AddRange(new Control[]{title,language,intro,packages,caption,path,browse,status,progress,help,start,close,banner});
        AcceptButton = start;
        CancelButton = close;
        browse.Click += (s,e)=>{
            using (var picker = new FolderBrowserDialog()) {
                picker.Description=T("Choose where to create the Tidefall 2.8H12 folder.","Tidefall 2.8H12 폴더를 만들 위치를 고르세요.");
                picker.ShowNewFolderButton=false;
                if (picker.ShowDialog(this)==DialogResult.OK) path.Text=P.Combine(picker.SelectedPath,"Tidefall 2.8H12");
            }
        };
        start.Click += (s,e)=>{
            if (launcher==null) Run();
            else {
                try { System.Diagnostics.Process.Start(P.GetDirectoryName(launcher)); }
                catch (Exception ex) { MessageBox.Show(this,ex.Message,Text); }
            }
        };
        close.Click += (s,e)=>Close();
        FormClosing += (s,e)=>{
            if (cancel==null) return;
            e.Cancel=true;
            close.Enabled=false;
            status.Text=T("Cancelling…","취소 중…");
            cancel.Cancel();
        };
        Translate();
    }
    void Translate() {
        bool ready=launcher!=null;
        title.Text=ready ? T("Tidefall is installed","타이드폴 설치 완료") : T("Install Tidefall","타이드폴 설치");
        intro.Text = ready
            ? T("Open the folder and run Tidefall.exe to choose your game mode.","폴더를 열고 Tidefall.exe를 실행해 게임 구성을 고르세요.")
            : T("You'll need your own copy of Total Annihilation.\nSetup downloads missing ZIPs from GitHub and checks each file with SHA-256.",
                "원작 Total Annihilation을 먼저 설치하세요.\n없는 ZIP만 GitHub에서 받습니다. 압축을 풀기 전에 각 파일의 SHA-256을 검사합니다.");
        packages.Text=ready
            ? T("Both ZIPs passed SHA-256 verification.\nTidefall 2.8H12    +    TA Reborn 1.1.6","두 ZIP의 SHA-256 검사 통과\nTidefall 2.8H12    +    TA Reborn 1.1.6")
            : Setup.Sources(Setup.Here);
        caption.Text=ready ? T("Launcher","실행기 경로") : T("New installation folder","새로 만들 설치 폴더");
        browse.Text=T("Browse…","찾기…");
        browse.Visible=!ready;
        path.ReadOnly=ready;
        if (ready) { path.Width=progress.Width; path.Text=launcher; }
        status.Text=ready ? T("100%    Ready to play","100%    설치 완료") :
            T("2 GiB free space required. Existing files are kept.","여유 공간 2 GiB가 필요합니다. 기존 파일은 그대로 둡니다.");
        start.Text=ready ? T("Open folder","폴더 열기") : T("Install","설치");
        close.Text=T("Close","닫기");
        help.Text=ready
            ? T("Check both paths, then choose Verify files and Breach drill.\nIf needed, choose the TA Reborn folder beside the Tidefall folder.",
                "두 경로를 확인한 뒤 파일 검사와 돌파 공격 훈련을 차례로 누르세요.\n필요하면 Tidefall 폴더와 나란히 있는 TA Reborn 폴더를 선택하세요.")
            : T("To reuse your ZIPs, put them next to this program with their original names, then reopen setup.\nYour saves and settings stay in place.",
                "이미 받은 ZIP은 이름을 그대로 유지해 설치 도우미 옆에 두고 다시 여세요.\n저장한 게임과 설정은 유지됩니다.");
    }
    async void Run() {
        string target=path.Text.Trim();
        start.Enabled=browse.Enabled=language.Enabled=false;
        path.ReadOnly=true;
        close.Text=T("Cancel","취소");
        progress.Value=0;
        cancel=new CancellationTokenSource();
        var token=cancel.Token;
        var clock=System.Diagnostics.Stopwatch.StartNew();
        string last="";
        string outcome=null;
        try {
            launcher=await Task.Run(()=>Setup.Install(target,Setup.Here,false,(n,msg)=>{
                if (last==msg && clock.ElapsedMilliseconds<100) return;
                clock.Restart(); last=msg;
                BeginInvoke((Action)(()=>{
                    if (cancel==null || token.IsCancellationRequested) return;
                    progress.Value=Math.Min(n,1000);
                    status.Text=String.Format("{0}%    {1}",progress.Value/10,msg);
                }));
            },token));
            progress.Value=1000;
        } catch (Exception ex) {
            outcome=token.IsCancellationRequested ? T("Cancelled.","설치를 취소했습니다.") : T("Installation stopped.","설치를 중단했습니다.");
            if (!token.IsCancellationRequested)
                MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            progress.Value=0;
        } finally {
            cancel.Dispose();
            cancel=null;
            start.Enabled=browse.Enabled=language.Enabled=close.Enabled=true;
            Translate();
            if (outcome!=null) status.Text=outcome;
        }
    }
}

