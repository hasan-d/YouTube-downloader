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
            SuspendLayout();
            // 
            // txtUrl
            // 
            txtUrl.BackColor = SystemColors.ActiveCaption;
            txtUrl.Location = new Point(12, 22);
            txtUrl.Name = "txtUrl";
            txtUrl.PlaceholderText = "Unesi YouTube URL...";
            txtUrl.Size = new Size(318, 23);
            txtUrl.TabIndex = 0;
            // 
            // comboFormat
            // 
            comboFormat.BackColor = SystemColors.GrayText;
            comboFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFormat.FormattingEnabled = true;
            comboFormat.Location = new Point(60, 61);
            comboFormat.Name = "comboFormat";
            comboFormat.Size = new Size(200, 23);
            comboFormat.TabIndex = 1;
            // 
            // btnDownloadVideo
            // 
            btnDownloadVideo.BackColor = Color.DodgerBlue;
            btnDownloadVideo.FlatAppearance.BorderSize = 0;
            btnDownloadVideo.Location = new Point(60, 371);
            btnDownloadVideo.Name = "btnDownloadVideo";
            btnDownloadVideo.Size = new Size(200, 44);
            btnDownloadVideo.TabIndex = 2;
            btnDownloadVideo.Text = "Preuzmi";
            btnDownloadVideo.UseVisualStyleBackColor = false;
            btnDownloadVideo.Click += btnDownloadVideo_Click;
            // 
            // labelStatus
            // 
            labelStatus.BackColor = Color.Gray;
            labelStatus.Location = new Point(30, 482);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(274, 47);
            labelStatus.TabIndex = 3;
            labelStatus.Text = "Status: spreman.";
            labelStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnChooseFolder
            // 
            btnChooseFolder.BackColor = Color.Gray;
            btnChooseFolder.Location = new Point(30, 433);
            btnChooseFolder.Name = "btnChooseFolder";
            btnChooseFolder.Size = new Size(130, 30);
            btnChooseFolder.TabIndex = 4;
            btnChooseFolder.Text = "Izaberi folder";
            btnChooseFolder.UseVisualStyleBackColor = false;
            btnChooseFolder.Click += btnChooseFolder_Click;
            // 
            // lblFolder
            // 
            lblFolder.AutoEllipsis = true;
            lblFolder.Location = new Point(176, 433);
            lblFolder.Name = "lblFolder";
            lblFolder.Size = new Size(128, 30);
            lblFolder.TabIndex = 5;
            lblFolder.Text = "Folder nije odabran";
            lblFolder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStart
            // 
            lblStart.Location = new Point(10, 120);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(150, 20);
            lblStart.TabIndex = 6;
            lblStart.Text = "Početak (npr. 00:01:00):";
            // 
            // txtStart
            // 
            txtStart.Location = new Point(160, 120);
            txtStart.Name = "txtStart";
            txtStart.Size = new Size(100, 23);
            txtStart.TabIndex = 7;
            // 
            // lblEnd
            // 
            lblEnd.Location = new Point(10, 150);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(150, 20);
            lblEnd.TabIndex = 8;
            lblEnd.Text = "Kraj (npr. 00:02:30):";
            // 
            // txtEnd
            // 
            txtEnd.Location = new Point(160, 150);
            txtEnd.Name = "txtEnd";
            txtEnd.Size = new Size(100, 23);
            txtEnd.TabIndex = 9;
            // 
            // lblQuality
            // 
            lblQuality.Location = new Point(10, 180);
            lblQuality.Name = "lblQuality";
            lblQuality.Size = new Size(100, 20);
            lblQuality.TabIndex = 10;
            lblQuality.Text = "Kvalitet:";
            // 
            // comboQuality
            // 
            comboQuality.Items.AddRange(new object[] { "best", "720p", "1080p" });
            comboQuality.Location = new Point(160, 180);
            comboQuality.Name = "comboQuality";
            comboQuality.Size = new Size(100, 23);
            comboQuality.TabIndex = 11;
            // 
            // chkSubs
            // 
            chkSubs.Location = new Point(20, 240);
            chkSubs.Name = "chkSubs";
            chkSubs.Size = new Size(176, 24);
            chkSubs.TabIndex = 12;
            chkSubs.Text = "Preuzmi titlove";
            // 
            // chkChapters
            // 
            chkChapters.Location = new Point(20, 265);
            chkChapters.Name = "chkChapters";
            chkChapters.Size = new Size(176, 24);
            chkChapters.TabIndex = 13;
            chkChapters.Text = "Podijeli po poglavljima";
            // 
            // chkThumbnail
            // 
            chkThumbnail.Location = new Point(20, 295);
            chkThumbnail.Name = "chkThumbnail";
            chkThumbnail.Size = new Size(176, 24);
            chkThumbnail.TabIndex = 14;
            chkThumbnail.Text = "Thumbnail";
            // 
            // chkMetadata
            // 
            chkMetadata.Location = new Point(20, 325);
            chkMetadata.Name = "chkMetadata";
            chkMetadata.Size = new Size(176, 24);
            chkMetadata.TabIndex = 14;
            chkMetadata.Text = "MetaData";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(342, 564);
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
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
    }
}
