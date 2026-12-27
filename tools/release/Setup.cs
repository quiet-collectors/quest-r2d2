// Build with build_installers.py using the Windows .NET Framework compiler.
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

internal static class Installer
{
    internal static readonly bool Flashpoint =
        Assembly.GetExecutingAssembly().GetManifestResourceNames().Contains("Flashpoint.zip");

    [STAThread]
    private static int Main(string[] args)
    {
        string name = Flashpoint ? @"Local\QuestR2D2FlashpointSetup" : @"Local\QuestR2D2WindowsSetup";
        using (var mutex = new Mutex(false, name))
        {
            bool acquired;
            try { acquired = mutex.WaitOne(0); }
            catch (AbandonedMutexException) { acquired = true; }
            if (!acquired)
            {
                if (args.Length == 0) MessageBox.Show("This installer is already open.");
                else Console.Error.WriteLine("This installer is already open.");
                return 2;
            }
            if (args.Length == 0)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new SetupForm());
                return 0;
            }
            if (args.Length != 2 || (args[0] != "--install" &&
                !(Flashpoint && args[0] == "--rollback"))) return 2;
            try
            {
                Console.WriteLine(Run(args[1], args[0] == "--rollback"));
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return 1;
            }
        }
    }

    internal static string Run(string folder, bool rollback)
    {
        if (String.IsNullOrWhiteSpace(folder) || !Path.IsPathRooted(folder) ||
            Path.GetPathRoot(folder).Length < 3)
            throw new ArgumentException("Choose a full folder path.");
        string target = new DirectoryInfo(folder).FullName;
        if (!Directory.Exists(target))
            throw new DirectoryNotFoundException("Choose an existing folder.");
        string parent = Flashpoint ? Path.GetTempPath() : target;
        string stage = Path.Combine(parent, "QuestSetup-" + Guid.NewGuid().ToString("N"));
        string resource = Flashpoint ? "Flashpoint.zip" : "Windows.zip";
        using (var data = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
        using (var hash = SHA256.Create())
        {
            if (BitConverter.ToString(hash.ComputeHash(data)).Replace("-", "") != SetupData.Sha256)
                throw new InvalidDataException("This download is incomplete. Download Setup again.");
            data.Position = 0;
            using (var archive = new ZipArchive(data, ZipArchiveMode.Read))
            {
                if (!Flashpoint && Directory.Exists(Path.Combine(target, "QuestForR2D2")))
                {
                    // Compare only packaged files. Never replace or merge a user's Saves.
                    foreach (var entry in archive.Entries)
                    {
                        string path = Path.Combine(target, entry.FullName);
                        if (!File.Exists(path) || new FileInfo(path).Length != entry.Length ||
                            !SameContents(entry, path, hash))
                            throw new IOException("This folder contains a different copy. Choose a new parent folder. Keep your old game and its Saves folder until you verify your progress.");
                    }
                    return SetupData.Title + " is already installed. All game files match. Setup left your saves untouched.";
                }
                Directory.CreateDirectory(stage);
                try
                {
                    archive.ExtractToDirectory(stage);
                    if (Flashpoint) return ApplyFlashpoint(stage, target, rollback);
                    string stagedGame = Path.Combine(stage, "QuestForR2D2");
                    Directory.CreateDirectory(Path.Combine(stagedGame, "Saves"));
                    // The destination is published only after extracting the entire game.
                    Directory.Move(stagedGame, Path.Combine(target, "QuestForR2D2"));
                    return SetupData.Title + " is ready. Copy any existing portable Saves folder next to QuestForR2D2.exe before playing. If Saves has no campaign, the game imports your old LocalLow save.";
                }
                finally
                {
                    // Only the private, randomly named extraction directory is temporary.
                    try { Directory.Delete(stage, true); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }
    }

    private static bool SameContents(ZipArchiveEntry entry, string path, HashAlgorithm hash)
    {
        using (var installed = File.OpenRead(path))
        using (var original = entry.Open())
            return hash.ComputeHash(installed).SequenceEqual(hash.ComputeHash(original));
    }

    private static string ApplyFlashpoint(string stage, string target, bool rollback)
    {
        // A quoted drive root ends in a backslash. Pass a path ending in "." instead.
        string action = rollback ? "rollback" : "install";
        var start = new ProcessStartInfo {
            FileName = Path.Combine(stage, @"runtime\python.exe"),
            WorkingDirectory = stage,
            Arguments = "-B -X utf8 tools\\graphics\\flashpoint_setup.py " + action +
                        " \"" + Path.Combine(target, ".") + "\"",
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            StandardErrorEncoding = Encoding.UTF8,
            StandardOutputEncoding = Encoding.UTF8
        };
        using (var process = Process.Start(start))
        {
            Task<string> errors = process.StandardError.ReadToEndAsync();
            string result = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();
            if (process.ExitCode != 0)
                throw new InvalidOperationException(String.IsNullOrWhiteSpace(errors.Result)
                    ? result : errors.Result.Trim());
            return result;
        }
    }
}

internal sealed class SetupForm : Form
{
    private readonly TextBox folder = new TextBox();
    private readonly Button browse = new Button();
    private readonly Button install = new Button();
    private readonly Button undo = new Button();
    private readonly Button close = new Button();
    private readonly Label status = new Label();
    private bool busy;
    private string gameFolder;

    internal SetupForm()
    {
        bool fp = Installer.Flashpoint;
        Text = SetupData.Title;
        Font = new Font("Segoe UI", 10);
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(578, 301);
        BackColor = Color.White;
        var heading = new Label {
            Text = fp ? "Flashpoint  ·  Unity Web Player" : "Windows  ·  " + SetupData.Title,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(21, 61, 110)
        };
        heading.SetBounds(21, 16, 540, 38);
        var help = new Label {
            Text = fp
                ? "Close Flashpoint and all games. Choose the Flashpoint Infinity 14.0.3 folder containing Data, FPSoftware and Launcher."
                : "Choose a writable folder for QuestForR2D2 (225 MB free). For upgrades, close the game and choose a new parent folder. This build is still in development."
        };
        help.SetBounds(23, 64, 530, fp ? 54 : 58);
        folder.SetBounds(25, 122, 423, 28);
        folder.AccessibleName = fp ? "Flashpoint folder" : "Parent folder for the game";
        folder.Text = fp ? "" : Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        browse.SetBounds(455, 119, 98, 32);
        browse.Text = "Browse…";
        browse.Click += ChooseFolder;
        status.SetBounds(23, 166, 530, 70);
        status.ForeColor = Color.FromArgb(68, 80, 95);
        status.Text = fp
            ? "Setup checks the game and runtime, then updates this game's Play button. Use Restore later to undo the change."
            : "Before first launch, copy any portable Saves folder next to QuestForR2D2.exe. If Saves has no campaign, the game imports your old LocalLow save automatically.";
        undo.SetBounds(25, 243, 110, 35);
        undo.Visible = fp;
        undo.Text = "Restore";
        undo.Click += delegate {
            if (MessageBox.Show(this, "Restore the original launch settings for this game?",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                StartSetup(true);
        };
        install.SetBounds(304, 243, 138, 35);
        install.Text = "Install";
        install.Click += delegate {
            if (gameFolder == null) StartSetup(false);
            else if (Directory.Exists(gameFolder))
                Process.Start(new ProcessStartInfo(gameFolder) { UseShellExecute = true });
            else MessageBox.Show(this, "The game folder has moved.", Text);
        };
        close.SetBounds(453, 243, 100, 35);
        close.Text = "Close";
        close.Click += delegate { Close(); };
        Controls.AddRange(new Control[] { heading, help, folder, browse, status, undo, install, close });
        AcceptButton = install;
        if (fp) ActiveControl = browse;
        CancelButton = close;
        FormClosing += (sender, e) => { if (busy) e.Cancel = true; };
    }

    private void ChooseFolder(object sender, EventArgs e)
    {
        using (var dialog = new FolderBrowserDialog())
        {
            dialog.Description = Installer.Flashpoint
                ? "Select the Flashpoint folder that contains Data and FPSoftware."
                : "Select the folder in which to create QuestForR2D2.";
            dialog.SelectedPath = folder.Text;
            dialog.ShowNewFolderButton = !Installer.Flashpoint;
            if (dialog.ShowDialog(this) == DialogResult.OK) folder.Text = dialog.SelectedPath;
        }
    }

    private async void StartSetup(bool rollback)
    {
        string path = folder.Text.Trim().Trim('"');
        busy = true;
        folder.Enabled = browse.Enabled = undo.Enabled = install.Enabled = close.Enabled = false;
        status.Text = rollback ? "Restoring the original launch settings…" : "Checking and installing files…";
        try
        {
            status.Text = await Task.Run(() => Installer.Run(path, rollback));
            if (!Installer.Flashpoint)
            {
                gameFolder = Path.Combine(path, "QuestForR2D2");
                install.Text = "Open folder";
            }
        }
        catch (Exception ex)
        {
            status.Text = "Check the folder and try again.";
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            busy = false;
            folder.Enabled = browse.Enabled = undo.Enabled = gameFolder == null;
            install.Enabled = close.Enabled = true;
        }
    }
}
