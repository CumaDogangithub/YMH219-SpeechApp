namespace YMH219_SpeechApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBanner = new Label();
            grpTts = new GroupBox();
            lblTtsInfo = new Label();
            btnClearSpeak = new Button();
            btnStopSpeak = new Button();
            btnPause = new Button();
            btnSpeak = new Button();
            txtSpeak = new TextBox();
            lblRateValue = new Label();
            trkRate = new TrackBar();
            lblRate = new Label();
            cmbVoice = new ComboBox();
            lblVoice = new Label();
            grpStt = new GroupBox();
            lblSttInfo = new Label();
            btnClearRecognized = new Button();
            btnSaveText = new Button();
            lstResults = new ListBox();
            lblResults = new Label();
            txtRecognized = new TextBox();
            lblHypothesis = new Label();
            prgAudioLevel = new ProgressBar();
            lblLevel = new Label();
            btnStopListen = new Button();
            btnListen = new Button();
            cmbRecognizer = new ComboBox();
            lblRecognizer = new Label();
            cmbMicrophone = new ComboBox();
            lblMicrophone = new Label();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            saveFileDialog = new SaveFileDialog();
            grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            grpStt.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // lblBanner
            //
            lblBanner.BackColor = Color.Gray;
            lblBanner.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBanner.ForeColor = Color.White;
            lblBanner.Location = new Point(12, 10);
            lblBanner.Name = "lblBanner";
            lblBanner.Size = new Size(916, 40);
            lblBanner.TabIndex = 0;
            lblBanner.Text = "HAZIR";
            lblBanner.TextAlign = ContentAlignment.MiddleCenter;
            //
            // grpTts
            //
            grpTts.Controls.Add(lblTtsInfo);
            grpTts.Controls.Add(btnClearSpeak);
            grpTts.Controls.Add(btnStopSpeak);
            grpTts.Controls.Add(btnPause);
            grpTts.Controls.Add(btnSpeak);
            grpTts.Controls.Add(txtSpeak);
            grpTts.Controls.Add(lblRateValue);
            grpTts.Controls.Add(trkRate);
            grpTts.Controls.Add(lblRate);
            grpTts.Controls.Add(cmbVoice);
            grpTts.Controls.Add(lblVoice);
            grpTts.Location = new Point(12, 58);
            grpTts.Name = "grpTts";
            grpTts.Size = new Size(452, 506);
            grpTts.TabIndex = 1;
            grpTts.TabStop = false;
            grpTts.Text = "Metinden Sese (Text-to-Speech)";
            //
            // lblTtsInfo
            //
            lblTtsInfo.Location = new Point(12, 454);
            lblTtsInfo.Name = "lblTtsInfo";
            lblTtsInfo.Size = new Size(428, 46);
            lblTtsInfo.TabIndex = 10;
            lblTtsInfo.Text = "Okuma servisi denetleniyor...";
            //
            // btnClearSpeak
            //
            btnClearSpeak.Location = new Point(330, 386);
            btnClearSpeak.Name = "btnClearSpeak";
            btnClearSpeak.Size = new Size(110, 30);
            btnClearSpeak.TabIndex = 9;
            btnClearSpeak.Text = "Temizle";
            btnClearSpeak.UseVisualStyleBackColor = true;
            btnClearSpeak.Click += btnClearSpeak_Click;
            //
            // btnStopSpeak
            //
            btnStopSpeak.Location = new Point(224, 386);
            btnStopSpeak.Name = "btnStopSpeak";
            btnStopSpeak.Size = new Size(100, 30);
            btnStopSpeak.TabIndex = 8;
            btnStopSpeak.Text = "Durdur";
            btnStopSpeak.UseVisualStyleBackColor = true;
            btnStopSpeak.Click += btnStopSpeak_Click;
            //
            // btnPause
            //
            btnPause.Location = new Point(118, 386);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(100, 30);
            btnPause.TabIndex = 7;
            btnPause.Text = "Duraklat";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            //
            // btnSpeak
            //
            btnSpeak.Location = new Point(12, 386);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.Size = new Size(100, 30);
            btnSpeak.TabIndex = 6;
            btnSpeak.Text = "Başlat";
            btnSpeak.UseVisualStyleBackColor = true;
            btnSpeak.Click += btnSpeak_Click;
            //
            // txtSpeak
            //
            txtSpeak.AcceptsReturn = true;
            txtSpeak.BackColor = SystemColors.Window;
            txtSpeak.HideSelection = false;
            txtSpeak.Location = new Point(12, 104);
            txtSpeak.MaxLength = 5000;
            txtSpeak.Multiline = true;
            txtSpeak.Name = "txtSpeak";
            txtSpeak.ScrollBars = ScrollBars.Vertical;
            txtSpeak.Size = new Size(428, 272);
            txtSpeak.TabIndex = 5;
            //
            // lblRateValue
            //
            lblRateValue.Location = new Point(352, 62);
            lblRateValue.Name = "lblRateValue";
            lblRateValue.Size = new Size(90, 18);
            lblRateValue.TabIndex = 4;
            lblRateValue.Text = "0 (normal)";
            //
            // trkRate
            //
            trkRate.LargeChange = 2;
            trkRate.Location = new Point(54, 54);
            trkRate.Minimum = -10;
            trkRate.Name = "trkRate";
            trkRate.Size = new Size(292, 45);
            trkRate.TabIndex = 3;
            trkRate.TickFrequency = 2;
            trkRate.ValueChanged += trkRate_ValueChanged;
            //
            // lblRate
            //
            lblRate.AutoSize = true;
            lblRate.Location = new Point(12, 62);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(26, 15);
            lblRate.TabIndex = 2;
            lblRate.Text = "Hız:";
            //
            // cmbVoice
            //
            cmbVoice.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVoice.FormattingEnabled = true;
            cmbVoice.Location = new Point(62, 24);
            cmbVoice.Name = "cmbVoice";
            cmbVoice.Size = new Size(378, 23);
            cmbVoice.TabIndex = 1;
            //
            // lblVoice
            //
            lblVoice.AutoSize = true;
            lblVoice.Location = new Point(12, 28);
            lblVoice.Name = "lblVoice";
            lblVoice.Size = new Size(26, 15);
            lblVoice.TabIndex = 0;
            lblVoice.Text = "Ses:";
            //
            // grpStt
            //
            grpStt.Controls.Add(lblSttInfo);
            grpStt.Controls.Add(btnClearRecognized);
            grpStt.Controls.Add(btnSaveText);
            grpStt.Controls.Add(lstResults);
            grpStt.Controls.Add(lblResults);
            grpStt.Controls.Add(txtRecognized);
            grpStt.Controls.Add(lblHypothesis);
            grpStt.Controls.Add(prgAudioLevel);
            grpStt.Controls.Add(lblLevel);
            grpStt.Controls.Add(btnStopListen);
            grpStt.Controls.Add(btnListen);
            grpStt.Controls.Add(cmbRecognizer);
            grpStt.Controls.Add(lblRecognizer);
            grpStt.Controls.Add(cmbMicrophone);
            grpStt.Controls.Add(lblMicrophone);
            grpStt.Location = new Point(476, 58);
            grpStt.Name = "grpStt";
            grpStt.Size = new Size(452, 506);
            grpStt.TabIndex = 2;
            grpStt.TabStop = false;
            grpStt.Text = "Sesten Metne (Speech-to-Text)";
            //
            // lblSttInfo
            //
            lblSttInfo.Location = new Point(12, 454);
            lblSttInfo.Name = "lblSttInfo";
            lblSttInfo.Size = new Size(428, 46);
            lblSttInfo.TabIndex = 14;
            lblSttInfo.Text = "Tanıma servisi denetleniyor...";
            //
            // btnClearRecognized
            //
            btnClearRecognized.Location = new Point(168, 416);
            btnClearRecognized.Name = "btnClearRecognized";
            btnClearRecognized.Size = new Size(100, 30);
            btnClearRecognized.TabIndex = 13;
            btnClearRecognized.Text = "Temizle";
            btnClearRecognized.UseVisualStyleBackColor = true;
            btnClearRecognized.Click += btnClearRecognized_Click;
            //
            // btnSaveText
            //
            btnSaveText.Location = new Point(12, 416);
            btnSaveText.Name = "btnSaveText";
            btnSaveText.Size = new Size(150, 30);
            btnSaveText.TabIndex = 12;
            btnSaveText.Text = "Metni Kaydet (.txt)";
            btnSaveText.UseVisualStyleBackColor = true;
            btnSaveText.Click += btnSaveText_Click;
            //
            // lstResults
            //
            lstResults.FormattingEnabled = true;
            lstResults.HorizontalScrollbar = true;
            lstResults.IntegralHeight = false;
            lstResults.ItemHeight = 15;
            lstResults.Location = new Point(12, 324);
            lstResults.Name = "lstResults";
            lstResults.Size = new Size(428, 82);
            lstResults.TabIndex = 11;
            //
            // lblResults
            //
            lblResults.AutoSize = true;
            lblResults.Location = new Point(12, 304);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(191, 15);
            lblResults.TabIndex = 10;
            lblResults.Text = "Tanıma kayıtları (zaman damgalı):";
            //
            // txtRecognized
            //
            txtRecognized.AcceptsReturn = true;
            txtRecognized.Location = new Point(12, 174);
            txtRecognized.Multiline = true;
            txtRecognized.Name = "txtRecognized";
            txtRecognized.ScrollBars = ScrollBars.Vertical;
            txtRecognized.Size = new Size(428, 122);
            txtRecognized.TabIndex = 9;
            //
            // lblHypothesis
            //
            lblHypothesis.ForeColor = Color.DimGray;
            lblHypothesis.Location = new Point(12, 152);
            lblHypothesis.Name = "lblHypothesis";
            lblHypothesis.Size = new Size(428, 18);
            lblHypothesis.TabIndex = 8;
            lblHypothesis.Text = "Algılanan: -";
            //
            // prgAudioLevel
            //
            prgAudioLevel.Location = new Point(116, 126);
            prgAudioLevel.Name = "prgAudioLevel";
            prgAudioLevel.Size = new Size(324, 18);
            prgAudioLevel.TabIndex = 7;
            //
            // lblLevel
            //
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(12, 127);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(98, 15);
            lblLevel.TabIndex = 6;
            lblLevel.Text = "Mikrofon düzeyi:";
            //
            // btnStopListen
            //
            btnStopListen.Location = new Point(158, 86);
            btnStopListen.Name = "btnStopListen";
            btnStopListen.Size = new Size(140, 30);
            btnStopListen.TabIndex = 5;
            btnStopListen.Text = "Dinlemeyi Durdur";
            btnStopListen.UseVisualStyleBackColor = true;
            btnStopListen.Click += btnStopListen_Click;
            //
            // btnListen
            //
            btnListen.Location = new Point(12, 86);
            btnListen.Name = "btnListen";
            btnListen.Size = new Size(140, 30);
            btnListen.TabIndex = 4;
            btnListen.Text = "Dinlemeyi Başlat";
            btnListen.UseVisualStyleBackColor = true;
            btnListen.Click += btnListen_Click;
            //
            // cmbRecognizer
            //
            cmbRecognizer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecognizer.DropDownWidth = 520;
            cmbRecognizer.FormattingEnabled = true;
            cmbRecognizer.Location = new Point(90, 24);
            cmbRecognizer.Name = "cmbRecognizer";
            cmbRecognizer.Size = new Size(350, 23);
            cmbRecognizer.TabIndex = 1;
            //
            // lblRecognizer
            //
            lblRecognizer.AutoSize = true;
            lblRecognizer.Location = new Point(12, 28);
            lblRecognizer.Name = "lblRecognizer";
            lblRecognizer.Size = new Size(71, 15);
            lblRecognizer.TabIndex = 0;
            lblRecognizer.Text = "Tanıma dili:";
            //
            // cmbMicrophone
            //
            cmbMicrophone.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMicrophone.DropDownWidth = 520;
            cmbMicrophone.FormattingEnabled = true;
            cmbMicrophone.Location = new Point(90, 54);
            cmbMicrophone.Name = "cmbMicrophone";
            cmbMicrophone.Size = new Size(350, 23);
            cmbMicrophone.TabIndex = 3;
            cmbMicrophone.DropDown += cmbMicrophone_DropDown;
            //
            // lblMicrophone
            //
            lblMicrophone.AutoSize = true;
            lblMicrophone.Location = new Point(12, 58);
            lblMicrophone.Name = "lblMicrophone";
            lblMicrophone.Size = new Size(58, 15);
            lblMicrophone.TabIndex = 2;
            lblMicrophone.Text = "Mikrofon:";
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 576);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(940, 22);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 3;
            statusStrip.Text = "statusStrip";
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(34, 17);
            lblStatus.Text = "Hazır";
            //
            // saveFileDialog
            //
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            saveFileDialog.Title = "Tanınan Metni Kaydet";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 598);
            Controls.Add(statusStrip);
            Controls.Add(grpStt);
            Controls.Add(grpTts);
            Controls.Add(lblBanner);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Speech-to-Text ve Text-to-Speech";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            grpTts.ResumeLayout(false);
            grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            grpStt.ResumeLayout(false);
            grpStt.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBanner;
        private GroupBox grpTts;
        private Label lblTtsInfo;
        private Button btnClearSpeak;
        private Button btnStopSpeak;
        private Button btnPause;
        private Button btnSpeak;
        private TextBox txtSpeak;
        private Label lblRateValue;
        private TrackBar trkRate;
        private Label lblRate;
        private ComboBox cmbVoice;
        private Label lblVoice;
        private GroupBox grpStt;
        private Label lblSttInfo;
        private Button btnClearRecognized;
        private Button btnSaveText;
        private ListBox lstResults;
        private Label lblResults;
        private TextBox txtRecognized;
        private Label lblHypothesis;
        private ProgressBar prgAudioLevel;
        private Label lblLevel;
        private Button btnStopListen;
        private Button btnListen;
        private ComboBox cmbRecognizer;
        private Label lblRecognizer;
        private ComboBox cmbMicrophone;
        private Label lblMicrophone;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private SaveFileDialog saveFileDialog;
    }
}
