using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO.Compression;

namespace YTDownloader
{
    public partial class Form1 : Form
    {
        private string selectedFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

        public Form1()
        {
            InitializeComponent();
            comboFormat.Items.Add("Video (najbolji kvalitet)");
            comboFormat.Items.Add("Audio (.mp3)");
            comboFormat.SelectedIndex = 0;
            lblFolder.Text = "Nema foldera odabranog.";
        }

        private async void btnDownloadVideo_Click(object sender, EventArgs e)
        {
            await DownloadYtDlpAndFfmpegAsync();

            TextBox txtStart = this.Controls.Find("txtStart", true).FirstOrDefault() as TextBox;
            TextBox txtEnd = this.Controls.Find("txtEnd", true).FirstOrDefault() as TextBox;
            ComboBox comboQuality = this.Controls.Find("comboQuality", true).FirstOrDefault() as ComboBox;
            CheckBox chkSubs = this.Controls.Find("chkSubs", true).FirstOrDefault() as CheckBox;
            CheckBox chkChapters = this.Controls.Find("chkChapters", true).FirstOrDefault() as CheckBox;
            CheckBox chkThumbnail = this.Controls.Find("chkThumbnail", true).FirstOrDefault() as CheckBox;
           CheckBox chkMetadata = this.Controls.Find("chkMetadata", true).FirstOrDefault() as CheckBox;


            string url = txtUrl.Text.Trim();
            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Unesi YouTube URL!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Snima u: " + selectedFolderPath);
            string ytDlpPath = Path.Combine(Application.StartupPath, "yt-dlp.exe");
            if (!File.Exists(ytDlpPath))
            {
                MessageBox.Show("yt-dlp.exe nije pronađen!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string outputOption = $"-o \"{Path.Combine(selectedFolderPath, "%(title)s [%(resolution)s] [%(id)s].%(ext)s")}\"";
            string args = "";

            // Start - End dio videa
            string start = txtStart.Text.Trim();
            string end = txtEnd.Text.Trim();
            string timeRange = (!string.IsNullOrEmpty(start) && !string.IsNullOrEmpty(end)) ? $"--download-sections \"*{start}-{end}\"" : "";

            // Format
            if (comboFormat.SelectedIndex == 0) // Video
            {
                string resolution = comboQuality.SelectedItem?.ToString() switch
                {
                    "720p" => "bestvideo[height<=720]+bestaudio",
                    "1080p" => "bestvideo[height<=1080]+bestaudio",
                    _ => "bestvideo+bestaudio"
                };
                args = $"-f \"{resolution}\" {timeRange}";
            }
            else // Audio
            {
                args = $"-x --audio-format mp3 {timeRange}";
            }

            // Dodaci
            if (chkSubs.Checked) args += " --write-subs --sub-lang en --convert-subs srt";
            if (chkChapters.Checked) args += " --split-chapters";
            if (chkThumbnail.Checked) args += " --write-thumbnail";
            if (chkMetadata.Checked) args += " --write-info-json";

            // Finalna komanda
            args += $" \"{url}\" {outputOption}";

            var psi = new ProcessStartInfo
            {
                FileName = ytDlpPath,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var proc = new Process();
            proc.StartInfo = psi;
            proc.OutputDataReceived += (s, ev) =>
            {
                if (!string.IsNullOrEmpty(ev.Data))
                    Invoke(() => labelStatus.Text = ev.Data);
            };
            proc.ErrorDataReceived += (s, ev) =>
            {
                if (!string.IsNullOrEmpty(ev.Data))
                    Invoke(() => labelStatus.Text = "ERROR: " + ev.Data);
            };

            proc.Start();
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();
            await Task.Run(() => proc.WaitForExit());

            Invoke(() => labelStatus.Text = "Gotovo!");
            
            Process.Start("explorer.exe", selectedFolderPath); // opens folder after download
        }


        private async Task DownloadYtDlpAndFfmpegAsync()
        {
            string ytDlpUrl = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe";
            string ytDlpPath = Path.Combine(Application.StartupPath, "yt-dlp.exe");
            string ffmpegZipUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip";
            string ffmpegZipPath = Path.Combine(Application.StartupPath, "ffmpeg.zip");
            string extractPath = Application.StartupPath;

            using WebClient client = new WebClient();

            if (!File.Exists(ytDlpPath))
            {
                labelStatus.Text = "Skidam yt-dlp...";
                await client.DownloadFileTaskAsync(ytDlpUrl, ytDlpPath);
            }

            if (!File.Exists(Path.Combine(extractPath, "ffmpeg.exe")))
            {
                labelStatus.Text = "Skidam ffmpeg...";
                await client.DownloadFileTaskAsync(ffmpegZipUrl, ffmpegZipPath);
                labelStatus.Text = "Raspakujem ffmpeg...";
                ZipFile.ExtractToDirectory(ffmpegZipPath, extractPath, true);
                File.Delete(ffmpegZipPath);

                var ffmpegExe = Directory.GetFiles(extractPath, "ffmpeg.exe", SearchOption.AllDirectories).FirstOrDefault();
                var ffprobeExe = Directory.GetFiles(extractPath, "ffprobe.exe", SearchOption.AllDirectories).FirstOrDefault();

                if (ffmpegExe != null)
                    File.Copy(ffmpegExe, Path.Combine(extractPath, "ffmpeg.exe"), true);
                if (ffprobeExe != null)
                    File.Copy(ffprobeExe, Path.Combine(extractPath, "ffprobe.exe"), true);
            }

            labelStatus.Text = "Alati spremni.";
        }

        private void btnChooseFolder_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "Izaberi folder za snimanje";
            dialog.SelectedPath = selectedFolderPath;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                selectedFolderPath = dialog.SelectedPath;
                lblFolder.Text = selectedFolderPath;
            }
        }
        
    }


}
