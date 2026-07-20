namespace YTDownloader
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtUrl = new TextBox();
            comboFormat = new ComboBox();
            btnDownloadVideo = new Button();
            labelStatus = new Label();
            btnChooseFolder = new Button();
            lblFolder = new Label();
            lblStart = new Label();
            txtStart = new TextBox();
            lblEnd = new Label();
            txtEnd = new TextBox();
            lblQuality = new Label();
            comboQuality = new ComboBox();
            chkSubs = new CheckBox();
            chkChapters = new CheckBox();
            chkThumbnail = new CheckBox();
            chkMetadata = new CheckBox();
            txtLog = new TextBox();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // txtUrl
            // 
            txtUrl.BackColor = SystemColors.ActiveCaption;
            txtUrl.Location = new Point(14, 29);
            txtUrl.Margin = new Padding(3, 4, 3, 4);
            txtUrl.Name = "txtUrl";
            txtUrl.PlaceholderText = "Unesi YouTube URL...";
            txtUrl.Size = new Size(363, 27);
            txtUrl.TabIndex = 0;
            // 
            // comboFormat
            // 
            comboFormat.BackColor = SystemColors.GrayText;
            comboFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFormat.FormattingEnabled = true;
            comboFormat.Location = new Point(69, 81);
            comboFormat.Margin = new Padding(3, 4, 3, 4);
            comboFormat.Name = "comboFormat";
            comboFormat.Size = new Size(228, 28);
            comboFormat.TabIndex = 1;
            // 
            // btnDownloadVideo
            // 
            btnDownloadVideo.BackColor = Color.DodgerBlue;
            btnDownloadVideo.FlatAppearance.BorderSize = 0;
            btnDownloadVideo.Location = new Point(69, 655);
            btnDownloadVideo.Margin = new Padding(3, 4, 3, 4);
            btnDownloadVideo.Name = "btnDownloadVideo";
            btnDownloadVideo.Size = new Size(229, 59);
            btnDownloadVideo.TabIndex = 2;
            btnDownloadVideo.Text = "Preuzmi";
            btnDownloadVideo.UseVisualStyleBackColor = false;
            btnDownloadVideo.Click += btnDownloadVideo_Click;
            // 
            // labelStatus
            // 
            labelStatus.BackColor = Color.Gray;
            labelStatus.Location = new Point(34, 789);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(313, 63);
            labelStatus.TabIndex = 3;
            labelStatus.Text = "Status: spreman.";
            labelStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnChooseFolder
            // 
            btnChooseFolder.BackColor = Color.Gray;
            btnChooseFolder.Location = new Point(33, 731);
            btnChooseFolder.Margin = new Padding(3, 4, 3, 4);
            btnChooseFolder.Name = "btnChooseFolder";
            btnChooseFolder.Size = new Size(149, 40);
            btnChooseFolder.TabIndex = 4;
            btnChooseFolder.Text = "Izaberi folder";
            btnChooseFolder.UseVisualStyleBackColor = false;
            btnChooseFolder.Click += btnChooseFolder_Click;
            // 
            // lblFolder
            // 
            lblFolder.AutoEllipsis = true;
            lblFolder.Location = new Point(201, 731);
            lblFolder.Name = "lblFolder";
            lblFolder.Size = new Size(146, 40);
            lblFolder.TabIndex = 5;
            lblFolder.Text = "Folder nije odabran";
            lblFolder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStart
            // 
            lblStart.Location = new Point(11, 160);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(171, 27);
            lblStart.TabIndex = 6;
            lblStart.Text = "Početak (npr. 00:01:00):";
            // 
            // txtStart
            // 
            txtStart.Location = new Point(183, 160);
            txtStart.Margin = new Padding(3, 4, 3, 4);
            txtStart.Name = "txtStart";
            txtStart.Size = new Size(114, 27);
            txtStart.TabIndex = 7;
            // 
            // lblEnd
            // 
            lblEnd.Location = new Point(11, 200);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(171, 27);
            lblEnd.TabIndex = 8;
            lblEnd.Text = "Kraj (npr. 00:02:30):";
            // 
            // txtEnd
            // 
            txtEnd.Location = new Point(183, 200);
            txtEnd.Margin = new Padding(3, 4, 3, 4);
            txtEnd.Name = "txtEnd";
            txtEnd.Size = new Size(114, 27);
            txtEnd.TabIndex = 9;
            // 
            // lblQuality
            // 
            lblQuality.Location = new Point(11, 240);
            lblQuality.Name = "lblQuality";
            lblQuality.Size = new Size(114, 27);
            lblQuality.TabIndex = 10;
            lblQuality.Text = "Kvalitet:";
            // 
            // comboQuality
            // 
            comboQuality.Items.AddRange(new object[] { "best", "720p", "1080p" });
            comboQuality.Location = new Point(183, 240);
            comboQuality.Margin = new Padding(3, 4, 3, 4);
            comboQuality.Name = "comboQuality";
            comboQuality.Size = new Size(114, 28);
            comboQuality.TabIndex = 11;
            // 
            // chkSubs
            // 
            chkSubs.Location = new Point(23, 320);
            chkSubs.Margin = new Padding(3, 4, 3, 4);
            chkSubs.Name = "chkSubs";
            chkSubs.Size = new Size(201, 32);
            chkSubs.TabIndex = 12;
            chkSubs.Text = "Preuzmi titlove";
            // 
            // chkChapters
            // 
            chkChapters.Location = new Point(23, 353);
            chkChapters.Margin = new Padding(3, 4, 3, 4);
            chkChapters.Name = "chkChapters";
            chkChapters.Size = new Size(201, 32);
            chkChapters.TabIndex = 13;
            chkChapters.Text = "Podijeli po poglavljima";
            // 
            // chkThumbnail
            // 
            chkThumbnail.Location = new Point(23, 393);
            chkThumbnail.Margin = new Padding(3, 4, 3, 4);
            chkThumbnail.Name = "chkThumbnail";
            chkThumbnail.Size = new Size(201, 32);
            chkThumbnail.TabIndex = 14;
            chkThumbnail.Text = "Thumbnail";
            // 
            // chkMetadata
            // 
            chkMetadata.Location = new Point(23, 433);
            chkMetadata.Margin = new Padding(3, 4, 3, 4);
            chkMetadata.Name = "chkMetadata";
            chkMetadata.Size = new Size(201, 32);
            chkMetadata.TabIndex = 14;
            chkMetadata.Text = "MetaData";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.Black;
            txtLog.ForeColor = Color.Lime;
            txtLog.Location = new Point(12, 565);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(318, 85);
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Gray;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(30, 535);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 25);
            btnUpdate.Text = "Ažuriraj yt-dlp";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(391, 880);
            Controls.Add(lblFolder);
            Controls.Add(btnChooseFolder);
            Controls.Add(labelStatus);
            Controls.Add(btnDownloadVideo);
            Controls.Add(comboFormat);
            Controls.Add(txtUrl);
            Controls.Add(lblStart);
            Controls.Add(txtStart);
            Controls.Add(lblEnd);
            Controls.Add(txtEnd);
            Controls.Add(lblQuality);
            Controls.Add(comboQuality);
            Controls.Add(chkSubs);
            Controls.Add(chkChapters);
            Controls.Add(chkMetadata);
            Controls.Add(chkThumbnail);
            Controls.Add(txtLog);
            Controls.Add(btnUpdate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YouTube Downloader by brzi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.ComboBox comboFormat;
        private System.Windows.Forms.Button btnDownloadVideo;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Button btnChooseFolder;
        private System.Windows.Forms.Label lblFolder;
        private Label lblStart;
        private TextBox txtStart;
        private Label lblEnd;
        private TextBox txtEnd;
        private Label lblQuality;
        private ComboBox comboQuality;
        private CheckBox chkSubs;
        private CheckBox chkChapters;
        private CheckBox chkThumbnail;
        private CheckBox chkMetadata;
        private TextBox txtLog;
        private Button btnUpdate;
    }
}
