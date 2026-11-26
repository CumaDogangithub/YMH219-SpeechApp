using System;
using System.Collections.Generic;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Metni sese çevirir (Text-to-Speech). Windows'un konuşma altyapısını (SAPI)
    /// System.Speech kütüphanesindeki SpeechSynthesizer sınıfı üzerinden kullanır.
    /// </summary>
    public class SpeechSynthesisService : IDisposable
    {
        public const int MinRate = -10;
        public const int MaxRate = 10;

        private readonly SpeechSynthesizer synthesizer = new SpeechSynthesizer();

        /// <summary>Şu anda okunan metnin kaydı. Önceki okumalardan geç gelen olayları ayırt etmek için tutulur.</summary>
        private Prompt? currentPrompt;

        /// <summary>Okuma sürerken sıradaki sözcüğe geçildiğinde tetiklenir: metindeki konum ve uzunluk.</summary>
        public event Action<int, int>? ProgressChanged;

        /// <summary>Okuma bittiğinde tetiklenir: iptal edildi mi ve varsa hata mesajı.</summary>
        public event Action<bool, string?>? Completed;

        public SpeechSynthesisService()
        {
            synthesizer.SpeakProgress += Synthesizer_SpeakProgress;
            synthesizer.SpeakCompleted += Synthesizer_SpeakCompleted;
        }

        /// <summary>Bilgisayarda yüklü ve etkin okuma seslerini döndürür.</summary>
        public List<VoiceOption> GetVoices()
        {
            var voices = new List<VoiceOption>();

            foreach (InstalledVoice voice in synthesizer.GetInstalledVoices())
            {
                if (voice.Enabled)
                    voices.Add(new VoiceOption(voice.VoiceInfo.Name, voice.VoiceInfo.Culture.Name));
            }

            return voices;
        }

        /// <summary>
        /// Metni seçilen ses ve hızla okumaya başlar. Okuma arka planda sürer;
        /// ilerleme ve bitiş olaylarla bildirilir.
        /// </summary>
        public void Speak(string text, string voiceName, int rate)
        {
            synthesizer.SelectVoice(voiceName);
            synthesizer.Rate = Math.Max(MinRate, Math.Min(MaxRate, rate));
            synthesizer.SetOutputToDefaultAudioDevice();

            currentPrompt = synthesizer.SpeakAsync(text);
        }

        public void Pause()
        {
            if (synthesizer.State == SynthesizerState.Speaking)
                synthesizer.Pause();
        }

        public void Resume()
        {
            if (synthesizer.State == SynthesizerState.Paused)
                synthesizer.Resume();
        }

        public void Stop()
        {
            bool wasPaused = synthesizer.State == SynthesizerState.Paused;

            synthesizer.SpeakAsyncCancelAll();

            // Duraklatılmış okuma iptal edildikten sonra sürdürülmezse sentezleyici duraklamış kalır.
            if (wasPaused)
                synthesizer.Resume();
        }

        private void Synthesizer_SpeakProgress(object? sender, SpeakProgressEventArgs e)
        {
            if (e.Prompt == currentPrompt)
                ProgressChanged?.Invoke(e.CharacterPosition, e.CharacterCount);
        }

        private void Synthesizer_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            // Durdurulmuş eski bir okumanın bitiş olayı, yeni başlayan okumayı etkilemesin.
            if (e.Prompt != currentPrompt)
                return;

            currentPrompt = null;
            Completed?.Invoke(e.Cancelled, e.Error?.Message);
        }

        public void Dispose()
        {
            synthesizer.SpeakProgress -= Synthesizer_SpeakProgress;
            synthesizer.SpeakCompleted -= Synthesizer_SpeakCompleted;
            Stop();
            synthesizer.Dispose();
        }
    }
}
