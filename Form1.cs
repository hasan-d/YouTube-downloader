using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO.Compression;

namespace YTDownloader
{
    public partial class Form1 : Form
    {
        private string selectedFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        private bool downloadInProgress;

        public Form1()
        {
            InitializeComponent();
            comboFormat.Items.Add("Video (najbolji kvalitet)");
            comboFormat.Items.Add("Audio (.mp3)");
            comboFormat.SelectedIndex = 0;
            lblFolder.Text = "Nema odabranog foldera.";
        }

        private async void btnDownloadVideo_Click(object sender, EventArgs e)
        {
            if (downloadInProgress)
                return;
            downloadInProgress = true;

            try
            {
                await DownloadYtDlpAndFfmpegAsync();

                string url = txtUrl.Text.Trim();
                if (string.IsNullOrWhiteSpace(url))
                {
                    MessageBox.Show("Unesi YouTube URL!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Directory.Exists(selectedFolderPath))
                {
                    MessageBox.Show($"Odabrani folder ne postoji:\n{selectedFolderPath}\n\nIzaberi drugi folder.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string ytDlpPath = Path.Combine(Application.StartupPath, "yt-dlp.exe");
                if (!File.Exists(ytDlpPath))
                {
                    MessageBox.Show("yt-dlp.exe nije pronađen!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string outputOption = $"-o \"{Path.Combine(selectedFolderPath, "%(title)s [%(resolution)s] [%(id)s].%(ext)s")}\"";
                string args = "";

                string start = txtStart.Text.Trim();
                string end = txtEnd.Text.Trim();
                string timeRange = (!string.IsNullOrEmpty(start) && !string.IsNullOrEmpty(end)) ? $"--download-sections \"*{start}-{end}\"" : "";

                if (comboFormat.SelectedIndex == 0)
                {
                    string resolution = comboQuality.SelectedItem?.ToString() switch
                    {
                        "720p" => "bestvideo[height<=720]+bestaudio",
                        "1080p" => "bestvideo[height<=1080]+bestaudio",
                        _ => "bestvideo+bestaudio"
                    };
                    args = $"-f \"{resolution}\" {timeRange}";
                }
                else
                {
                    args = $"-x --audio-format mp3 {timeRange}";
                }

                if (chkSubs.Checked) args += " --write-subs --sub-lang en --convert-subs srt";
                if (chkChapters.Checked) args += " --split-chapters";
                if (chkThumbnail.Checked) args += " --write-thumbnail";
                if (chkMetadata.Checked) args += " --write-info-json";

                args += $" --verbose \"{url}\" {outputOption}";

                txtLog.Clear();
                txtLog.AppendText($"Komanda: yt-dlp {args}{Environment.NewLine}{Environment.NewLine}");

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

                string errorOutput = "";

                proc.OutputDataReceived += (s, ev) =>
                {
                    if (!string.IsNullOrEmpty(ev.Data))
                        Invoke(() =>
                        {
                            labelStatus.Text = ev.Data;
                            txtLog.AppendText(ev.Data + Environment.NewLine);
                            txtLog.SelectionStart = txtLog.TextLength;
                            txtLog.ScrollToCaret();
                        });
                };

                proc.ErrorDataReceived += (s, ev) =>
                {
                    if (!string.IsNullOrEmpty(ev.Data))
                    {
                        errorOutput += ev.Data + Environment.NewLine;
                        Invoke(() =>
                        {
                            labelStatus.Text = ev.Data;
                            txtLog.AppendText(ev.Data + Environment.NewLine);
                            txtLog.SelectionStart = txtLog.TextLength;
                            txtLog.ScrollToCaret();
                        });
                    }
                };

                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();
                await Task.Run(() => proc.WaitForExit());

                if (proc.ExitCode != 0)
                {
                    Invoke(() => labelStatus.Text = $"Greška (kod {proc.ExitCode})");
                    MessageBox.Show($"yt-dlp je završio sa greškom (kod {proc.ExitCode}).\n\nDetalji:\n{errorOutput}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Invoke(() => labelStatus.Text = "Gotovo!");
                Process.Start("explorer.exe", selectedFolderPath);
            }
            finally
            {
                downloadInProgress = false;
            }
        }


        private async Task DownloadYtDlpAndFfmpegAsync()
        {
            string ytDlpUrl = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe";
            string ytDlpPath = Path.Combine(Application.StartupPath, "yt-dlp.exe");
            string ffmpegZipUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip";
            string ffmpegZipPath = Path.Combine(Application.StartupPath, "ffmpeg.zip");
            string extractPath = Application.StartupPath;

            using var httpClient = new HttpClient();

            if (!File.Exists(ytDlpPath))
            {
                labelStatus.Text = "Skidam yt-dlp...";
                using var ytResponse = await httpClient.GetAsync(ytDlpUrl);
                ytResponse.EnsureSuccessStatusCode();
                await using var ytFs = new FileStream(ytDlpPath, FileMode.Create, FileAccess.Write, FileShare.None);
                await ytResponse.Content.CopyToAsync(ytFs);
            }

            if (!File.Exists(Path.Combine(extractPath, "ffmpeg.exe")))
            {
                labelStatus.Text = "Skidam ffmpeg...";
                using var ffResponse = await httpClient.GetAsync(ffmpegZipUrl);
                ffResponse.EnsureSuccessStatusCode();
                await using var ffFs = new FileStream(ffmpegZipPath, FileMode.Create, FileAccess.Write, FileShare.None);
                await ffResponse.Content.CopyToAsync(ffFs);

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

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (downloadInProgress)
                return;

            string ytDlpPath = Path.Combine(Application.StartupPath, "yt-dlp.exe");

            if (File.Exists(ytDlpPath))
                File.Delete(ytDlpPath);

            labelStatus.Text = "Ažuriram yt-dlp...";
            txtLog.Clear();
            txtLog.AppendText("Skidam najnoviji yt-dlp..." + Environment.NewLine);

            using var httpClient = new HttpClient();
            using var response = await httpClient.GetAsync("https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe");
            response.EnsureSuccessStatusCode();
            await using var fs = new FileStream(ytDlpPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await response.Content.CopyToAsync(fs);

            labelStatus.Text = "yt-dlp ažuriran.";
            txtLog.AppendText("yt-dlp ažuriran na najnoviju verziju." + Environment.NewLine);
            MessageBox.Show("yt-dlp je ažuriran na najnoviju verziju.", "Uspjeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
    }


}
