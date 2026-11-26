using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private static readonly Color IdleColor = Color.FromArgb(97, 97, 97);         // gri: hazır
        private static readonly Color SpeakingColor = Color.FromArgb(46, 125, 50);    // yeşil: metin okunuyor
        private static readonly Color PausedColor = Color.FromArgb(230, 126, 0);      // turuncu: duraklatıldı
        private static readonly Color ListeningColor = Color.FromArgb(21, 101, 192);  // mavi: mikrofon dinleniyor
        private static readonly Color ErrorTextColor = Color.Firebrick;

        private const string NoHypothesisText = "Algılanan: -";

        private readonly List<RecognitionEntry> entries = new List<RecognitionEntry>();

        private SpeechSynthesisService? synthesis;
        private SpeechRecognitionService? recognition;

        /// <summary>Okuma servisi kullanılamıyorsa nedeni; kullanılabiliyorsa null.</summary>
        private string? synthesisProblem;

        /// <summary>Tanıma servisi kullanılamıyorsa nedeni; kullanılabiliyorsa null.</summary>
        private string? recognitionProblem;

        private ActiveOperation activeOperation = ActiveOperation.None;

        public Form1()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        // Açılış ve kapanış
        // ------------------------------------------------------------------

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeSynthesis();
            InitializeRecognition();
            UpdateRateLabel();
            SetOperation(ActiveOperation.None);
            SetStatus("Hazır.");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Ses aygıtı ve konuşma motoru gibi kaynaklar uygulama kapanırken serbest bırakılır.
            try
            {
                synthesis?.Dispose();
                recognition?.Dispose();
            }
            catch (Exception)
            {
                // Kapanış sırasında konuşma servisinden gelen hatalar kullanıcıyı ilgilendirmez.
            }
        }

        /// <summary>
        /// Okuma servisini başlatır ve yüklü sesleri listeler. Servis kullanılamıyorsa
        /// uygulama kapanmaz; neden saklanır ve kullanıcıya gösterilir.
        /// </summary>
        private void InitializeSynthesis()
        {
            try
            {
                synthesis = new SpeechSynthesisService();
                synthesis.ProgressChanged += Synthesis_ProgressChanged;
                synthesis.Completed += Synthesis_Completed;

                List<VoiceOption> voices = synthesis.GetVoices();
                foreach (VoiceOption voice in voices)
                    cmbVoice.Items.Add(voice);

                if (voices.Count == 0)
                {
                    synthesisProblem = "Bu bilgisayarda yüklü bir okuma sesi bulunamadı. "
                        + "Windows Ayarlar > Saat ve dil > Dil ve bölge bölümünden İngilizce (ABD) dilini "
                        + "'Metin okuma' özelliğiyle birlikte ekleyin.";
                }
                else
                {
                    cmbVoice.SelectedIndex = 0;
                    lblTtsInfo.Text = voices.Count + " ses bulundu. Metni yazıp Başlat düğmesine basın. "
                        + "Metin, seçilen sesin diliyle okunur.";
                }
            }
            catch (Exception ex)
            {
                // System.Speech, Windows konuşma servisine erişemediğinde farklı türlerde istisna fırlatabilir.
                synthesis = null;
                synthesisProblem = "Windows konuşma (ses sentezi) servisine erişilemedi: " + ex.Message;
            }

            if (synthesisProblem != null)
            {
                lblTtsInfo.ForeColor = ErrorTextColor;
                lblTtsInfo.Text = synthesisProblem;
            }
        }

        /// <summary>
        /// Tanıma servisini başlatır; yüklü tanıma dillerini ve bağlı mikrofonları listeler.
        /// </summary>
        private void InitializeRecognition()
        {
            try
            {
                recognition = new SpeechRecognitionService();
                recognition.TextRecognized += Recognition_TextRecognized;
                recognition.TextHypothesized += Recognition_TextHypothesized;
                recognition.SpeechRejected += Recognition_SpeechRejected;
                recognition.AudioLevelChanged += Recognition_AudioLevelChanged;
                recognition.Stopped += Recognition_Stopped;

                List<RecognizerOption> recognizers = recognition.GetRecognizers();
                foreach (RecognizerOption recognizer in recognizers)
                    cmbRecognizer.Items.Add(recognizer);

                if (recognizers.Count == 0)
                {
                    recognitionProblem = "Bu bilgisayarda yüklü bir konuşma tanıma motoru bulunamadı. "
                        + "Windows Ayarlar > Saat ve dil > Dil ve bölge bölümünden İngilizce (ABD) dilini "
                        + "'Konuşma tanıma' özelliğiyle birlikte ekleyin.";
                }
                else
                {
                    cmbRecognizer.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                recognition = null;
                recognitionProblem = "Windows konuşma tanıma servisine erişilemedi: " + ex.Message;
            }

            RefreshMicrophones();
        }

        /// <summary>
        /// Mikrofon listesini bağlı aygıtlara göre yeniler. Önceden seçili mikrofon hâlâ bağlıysa
        /// seçili kalır; değilse ilk sıradaki (Windows'un varsayılan) mikrofon seçilir.
        /// </summary>
        private void RefreshMicrophones()
        {
            MicrophoneOption? previous = cmbMicrophone.SelectedItem as MicrophoneOption;
            var microphones = new List<MicrophoneOption>();

            if (recognition != null)
            {
                try
                {
                    microphones = recognition.GetMicrophones();
                }
                catch (Exception)
                {
                    // Aygıt listesi okunamazsa (örneğin tam o sırada bir aygıt çıkarıldıysa) liste boş kalır.
                }
            }

            cmbMicrophone.BeginUpdate();
            cmbMicrophone.Items.Clear();
            foreach (MicrophoneOption microphone in microphones)
                cmbMicrophone.Items.Add(microphone);
            cmbMicrophone.EndUpdate();

            if (microphones.Count > 0)
                cmbMicrophone.SelectedIndex = FindMicrophoneIndex(microphones, previous);

            UpdateSttInfo();
        }

        /// <summary>
        /// Listede verilen mikrofonun sırasını bulur; bulunamazsa 0 döndürür.
        /// Aynı adda iki aygıt olabileceği için önce sıra numarası da aynı olan aranır.
        /// </summary>
        private static int FindMicrophoneIndex(List<MicrophoneOption> microphones, MicrophoneOption? wanted)
        {
            if (wanted == null)
                return 0;

            int index = microphones.FindIndex(m => m.Name == wanted.Name && m.DeviceNumber == wanted.DeviceNumber);
            if (index < 0)
                index = microphones.FindIndex(m => m.Name == wanted.Name);

            return Math.Max(0, index);
        }

        /// <summary>Tanıma bölümünün altındaki bilgi satırını güncel duruma göre yazar.</summary>
        private void UpdateSttInfo()
        {
            if (recognitionProblem != null)
            {
                lblSttInfo.ForeColor = ErrorTextColor;
                lblSttInfo.Text = recognitionProblem;
            }
            else if (cmbMicrophone.Items.Count == 0)
            {
                lblSttInfo.ForeColor = ErrorTextColor;
                lblSttInfo.Text = "Mikrofon bulunamadı. Mikrofonu bağladıktan sonra Mikrofon listesini yeniden açın.";
            }
            else
            {
                lblSttInfo.ForeColor = SystemColors.ControlText;
                lblSttInfo.Text = cmbRecognizer.Items.Count + " tanıma dili ve " + cmbMicrophone.Items.Count
                    + " mikrofon bulundu. Dinlemeyi başlatıp seçili dilde konuşun. "
                    + "Windows'un bu tanıma motoru Türkçeyi desteklemez.";
            }
        }

        // ------------------------------------------------------------------
        // Metinden sese (Text-to-Speech)
        // ------------------------------------------------------------------

        private void btnSpeak_Click(object sender, EventArgs e)
        {
            if (synthesis == null || synthesisProblem != null)
            {
                ShowError(synthesisProblem ?? "Okuma servisi kullanılamıyor.");
                return;
            }

            if (txtSpeak.Text.Trim().Length == 0)
            {
                ShowWarning("Önce okunacak metni yazın.");
                txtSpeak.Focus();
                return;
            }

            VoiceOption? voice = cmbVoice.SelectedItem as VoiceOption;
            if (voice == null)
            {
                ShowWarning("Listeden bir ses seçin.");
                return;
            }

            try
            {
                synthesis.Speak(txtSpeak.Text, voice.Name, trkRate.Value);
            }
            catch (Exception ex)
            {
                SetStatus("Metin okunamadı.");
                ShowError("Metin okunamadı." + Environment.NewLine + Environment.NewLine + ex.Message
                    + Environment.NewLine + Environment.NewLine
                    + "Hoparlör veya kulaklığın bağlı olduğunu ve seçilen sesin kullanılabilir olduğunu kontrol edin.");
                return;
            }

            SetOperation(ActiveOperation.Speaking);
            SetStatus("Metin okunuyor. Ses: " + voice.Name);
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (synthesis == null)
                return;

            if (activeOperation == ActiveOperation.Speaking)
            {
                synthesis.Pause();
                SetOperation(ActiveOperation.Paused);
                SetStatus("Okuma duraklatıldı. Devam Et ile sürdürebilirsiniz.");
            }
            else if (activeOperation == ActiveOperation.Paused)
            {
                synthesis.Resume();
                SetOperation(ActiveOperation.Speaking);
                SetStatus("Okuma sürüyor.");
            }
        }

        private void btnStopSpeak_Click(object sender, EventArgs e)
        {
            StopSpeaking();
            SetStatus("Okuma durduruldu.");
        }

        private void btnClearSpeak_Click(object sender, EventArgs e)
        {
            StopSpeaking();
            txtSpeak.Clear();
            txtSpeak.Focus();
            SetStatus("Okuma metni temizlendi.");
        }

        private void StopSpeaking()
        {
            if (synthesis == null)
                return;

            if (activeOperation != ActiveOperation.Speaking && activeOperation != ActiveOperation.Paused)
                return;

            synthesis.Stop();
            txtSpeak.SelectionLength = 0;
            SetOperation(ActiveOperation.None);
        }

        private void trkRate_ValueChanged(object sender, EventArgs e)
        {
            UpdateRateLabel();
        }

        private void UpdateRateLabel()
        {
            int rate = trkRate.Value;

            if (rate == 0)
                lblRateValue.Text = "0 (normal)";
            else if (rate > 0)
                lblRateValue.Text = "+" + rate + " (hızlı)";
            else
                lblRateValue.Text = rate + " (yavaş)";
        }

        /// <summary>Okunan sözcüğü metin kutusunda seçili göstererek ilerlemeyi belli eder.</summary>
        private void Synthesis_ProgressChanged(int position, int length)
        {
            RunOnUiThread(() =>
            {
                if (activeOperation != ActiveOperation.Speaking)
                    return;

                if (position < 0 || length < 0 || position + length > txtSpeak.TextLength)
                    return;

                txtSpeak.Select(position, length);
                txtSpeak.ScrollToCaret();
            });
        }

        private void Synthesis_Completed(bool cancelled, string? errorMessage)
        {
            RunOnUiThread(() =>
            {
                txtSpeak.SelectionLength = 0;
                SetOperation(ActiveOperation.None);

                if (errorMessage != null)
                {
                    SetStatus("Okuma sırasında hata oluştu.");
                    ShowError("Okuma sırasında hata oluştu." + Environment.NewLine + Environment.NewLine + errorMessage);
                }
                else if (!cancelled)
                {
                    SetStatus("Okuma tamamlandı.");
                }
            });
        }

        // ------------------------------------------------------------------
        // Sesten metne (Speech-to-Text)
        // ------------------------------------------------------------------

        private void btnListen_Click(object sender, EventArgs e)
        {
            if (recognition == null || recognitionProblem != null)
            {
                ShowError(recognitionProblem ?? "Konuşma tanıma servisi kullanılamıyor.");
                return;
            }

            RecognizerOption? recognizer = cmbRecognizer.SelectedItem as RecognizerOption;
            if (recognizer == null)
            {
                ShowWarning("Listeden bir tanıma dili seçin.");
                return;
            }

            // Mikrofon seçildikten sonra çıkarılmış olabilir; liste dinlemeden hemen önce yenilenir.
            string? selectedName = (cmbMicrophone.SelectedItem as MicrophoneOption)?.Name;
            RefreshMicrophones();

            MicrophoneOption? microphone = cmbMicrophone.SelectedItem as MicrophoneOption;
            if (microphone == null)
            {
                ShowWarning("Mikrofon bulunamadı. Mikrofonun bağlı olduğunu kontrol edin.");
                return;
            }

            if (selectedName != null && microphone.Name != selectedName)
            {
                ShowWarning("Seçili mikrofon artık bağlı değil: " + selectedName + Environment.NewLine + Environment.NewLine
                    + "Listeden bir mikrofon seçip yeniden deneyin.");
                return;
            }

            // Tanıma motorunun ve dikte sözlüğünün yüklenmesi birkaç saniye sürebilir.
            SetStatus("Konuşma tanıma motoru hazırlanıyor...");
            statusStrip.Refresh();
            Cursor = Cursors.WaitCursor;

            try
            {
                recognition.Start(recognizer.Id, microphone);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                SetStatus("Mikrofon dinlenemedi.");
                ShowError("Mikrofon dinlenemedi: " + microphone.Name + Environment.NewLine + Environment.NewLine + ex.Message
                    + Environment.NewLine + Environment.NewLine
                    + "Mikrofonun bağlı olduğunu ve Windows Ayarlar > Gizlilik ve güvenlik > Mikrofon "
                    + "bölümünde masaüstü uygulamalarına izin verildiğini kontrol edin.");
                return;
            }

            Cursor = Cursors.Default;
            SetOperation(ActiveOperation.Listening);
            SetStatus("Mikrofon dinleniyor: " + microphone.Name + " (" + recognizer.CultureName + ").");
        }

        /// <summary>Liste her açıldığında yenilenir; sonradan takılan mikrofon da görünür.</summary>
        private void cmbMicrophone_DropDown(object sender, EventArgs e)
        {
            RefreshMicrophones();
        }

        private void btnStopListen_Click(object sender, EventArgs e)
        {
            if (recognition == null || activeOperation != ActiveOperation.Listening)
                return;

            recognition.Stop();
            ResetListeningIndicators();
            SetOperation(ActiveOperation.None);
            SetStatus("Dinleme durduruldu.");
        }

        private void btnClearRecognized_Click(object sender, EventArgs e)
        {
            entries.Clear();
            txtRecognized.Clear();
            lstResults.Items.Clear();
            lblHypothesis.Text = NoHypothesisText;
            SetStatus("Tanınan metin temizlendi.");
        }

        private void btnSaveText_Click(object sender, EventArgs e)
        {
            if (txtRecognized.Text.Trim().Length == 0)
            {
                ShowWarning("Kaydedilecek metin yok.");
                return;
            }

            saveFileDialog.FileName = "taninan_metin_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                TextFileWriter.Save(saveFileDialog.FileName, txtRecognized.Text, entries);
                SetStatus("Metin kaydedildi: " + Path.GetFileName(saveFileDialog.FileName));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                SetStatus("Dosya kaydedilemedi.");
                ShowError("Dosya kaydedilemedi." + Environment.NewLine + Environment.NewLine + ex.Message);
            }
        }

        /// <summary>Tanınan ifade metin alanına ve zaman damgalı listeye eklenir.</summary>
        private void Recognition_TextRecognized(RecognitionEntry entry)
        {
            RunOnUiThread(() =>
            {
                entries.Add(entry);
                txtRecognized.AppendText(entry.Text + " ");

                lstResults.Items.Add(entry.ToString());
                lstResults.TopIndex = lstResults.Items.Count - 1;

                lblHypothesis.Text = NoHypothesisText;
                SetStatus("Tanındı: " + entry.Text);
            });
        }

        private void Recognition_TextHypothesized(string text)
        {
            RunOnUiThread(() => lblHypothesis.Text = "Algılanan: " + text);
        }

        private void Recognition_SpeechRejected()
        {
            RunOnUiThread(() =>
            {
                lblHypothesis.Text = NoHypothesisText;
                SetStatus("Söylenen anlaşılamadı. Daha net ve mikrofona yakın konuşmayı deneyin.");
            });
        }

        private void Recognition_AudioLevelChanged(int level)
        {
            RunOnUiThread(() =>
            {
                if (activeOperation == ActiveOperation.Listening)
                    prgAudioLevel.Value = Math.Max(prgAudioLevel.Minimum, Math.Min(prgAudioLevel.Maximum, level));
            });
        }

        /// <summary>
        /// Dinleme sona erdiğinde çalışır. Kullanıcı durdurmadıysa (örneğin mikrofon çıkarıldıysa)
        /// arayüz hazır durumuna döner ve hata varsa bildirilir.
        /// </summary>
        private void Recognition_Stopped(string? errorMessage)
        {
            RunOnUiThread(() =>
            {
                if (activeOperation == ActiveOperation.Listening)
                {
                    ResetListeningIndicators();
                    SetOperation(ActiveOperation.None);
                    SetStatus("Dinleme sona erdi.");
                }

                if (errorMessage != null)
                {
                    RefreshMicrophones();   // çıkarılan mikrofon listeden düşsün
                    ShowError("Konuşma tanıma durdu." + Environment.NewLine + Environment.NewLine + errorMessage
                        + Environment.NewLine + Environment.NewLine + "Mikrofon bağlantısını kontrol edin.");
                }
            });
        }

        private void ResetListeningIndicators()
        {
            prgAudioLevel.Value = prgAudioLevel.Minimum;
            lblHypothesis.Text = NoHypothesisText;
        }

        // ------------------------------------------------------------------
        // Arayüz güncelleme
        // ------------------------------------------------------------------

        /// <summary>
        /// Etkin işlemi değiştirir; durum göstergesini ve düğmelerin etkinliğini buna göre ayarlar.
        /// Okuma ve dinleme aynı anda çalışmaz.
        /// </summary>
        private void SetOperation(ActiveOperation operation)
        {
            activeOperation = operation;

            bool idle = operation == ActiveOperation.None;
            bool reading = operation == ActiveOperation.Speaking || operation == ActiveOperation.Paused;
            bool listening = operation == ActiveOperation.Listening;

            btnSpeak.Enabled = idle;
            btnPause.Enabled = reading;
            btnPause.Text = operation == ActiveOperation.Paused ? "Devam Et" : "Duraklat";
            btnStopSpeak.Enabled = reading;
            cmbVoice.Enabled = idle;
            trkRate.Enabled = idle;
            txtSpeak.ReadOnly = reading;   // okuma sürerken metin değişmesin

            btnListen.Enabled = idle;
            btnStopListen.Enabled = listening;
            cmbRecognizer.Enabled = idle;
            cmbMicrophone.Enabled = idle;

            switch (operation)
            {
                case ActiveOperation.Speaking:
                    lblBanner.Text = "METİN OKUNUYOR (Text-to-Speech)";
                    lblBanner.BackColor = SpeakingColor;
                    break;
                case ActiveOperation.Paused:
                    lblBanner.Text = "OKUMA DURAKLATILDI";
                    lblBanner.BackColor = PausedColor;
                    break;
                case ActiveOperation.Listening:
                    lblBanner.Text = "MİKROFON DİNLENİYOR (Speech-to-Text)";
                    lblBanner.BackColor = ListeningColor;
                    break;
                default:
                    lblBanner.Text = "HAZIR - Etkin işlem yok";
                    lblBanner.BackColor = IdleColor;
                    break;
            }
        }

        /// <summary>
        /// Konuşma olayları başka bir iş parçacığından gelirse arayüz güncellemesi
        /// arayüz iş parçacığına aktarılır.
        /// </summary>
        private void RunOnUiThread(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
