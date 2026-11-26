using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Speech.AudioFormat;
using System.Speech.Recognition;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Mikrofondan alınan konuşmayı metne çevirir (Speech-to-Text). Windows'un konuşma tanıma
    /// altyapısını System.Speech kütüphanesindeki SpeechRecognitionEngine sınıfı üzerinden kullanır.
    /// System.Speech yalnızca varsayılan mikrofonu dinleyebildiği için ses, seçilen mikrofondan
    /// NAudio ile kaydedilir ve tanıma motoruna bir akış (stream) olarak verilir.
    /// </summary>
    public class SpeechRecognitionService : IDisposable
    {
        private SpeechRecognitionEngine? engine;
        private WaveInEvent? audioCapture;
        private BufferedAudioStream? audioStream;

        /// <summary>Kayıt dinleme sürerken hata ile kesildiyse (örneğin mikrofon çıkarıldıysa) hata mesajı.</summary>
        private string? captureError;

        // Tanıma motorunun beklediği ses biçimi: 16 kHz, 16 bit, tek kanal.
        private static readonly WaveFormat CaptureFormat = new WaveFormat(16000, 16, 1);

        public bool IsListening { get; private set; }

        /// <summary>Bir ifade kesin olarak tanındığında tetiklenir.</summary>
        public event Action<RecognitionEntry>? TextRecognized;

        /// <summary>Konuşma sürerken motorun geçici tahmini değiştiğinde tetiklenir.</summary>
        public event Action<string>? TextHypothesized;

        /// <summary>Ses algılandı ama anlaşılamadığında tetiklenir.</summary>
        public event Action? SpeechRejected;

        /// <summary>Mikrofon ses düzeyi (0-100) değiştiğinde tetiklenir.</summary>
        public event Action<int>? AudioLevelChanged;

        /// <summary>Dinleme sona erdiğinde tetiklenir. Hata ile bittiyse parametre hata mesajıdır.</summary>
        public event Action<string?>? Stopped;

        /// <summary>Bilgisayarda yüklü konuşma tanıma motorlarını döndürür.</summary>
        public List<RecognizerOption> GetRecognizers()
        {
            var recognizers = new List<RecognizerOption>();

            foreach (RecognizerInfo info in SpeechRecognitionEngine.InstalledRecognizers())
                recognizers.Add(new RecognizerOption(info.Id, info.Culture.Name, info.Description));

            return recognizers;
        }

        /// <summary>
        /// Bilgisayara bağlı kayıt aygıtlarını (mikrofonları) döndürür.
        /// İlk sıradaki aygıt Windows'un varsayılan mikrofonudur.
        /// </summary>
        public List<MicrophoneOption> GetMicrophones()
        {
            var microphones = new List<MicrophoneOption>();
            List<string> fullNames = GetFullDeviceNames();

            for (int i = 0; i < WaveInEvent.DeviceCount; i++)
            {
                string name = WaveInEvent.GetCapabilities(i).ProductName;

                // Windows bu listede aygıt adını 31 karakterde keser; tam ad varsa o gösterilir.
                foreach (string fullName in fullNames)
                {
                    if (fullName.StartsWith(name, StringComparison.Ordinal))
                    {
                        name = fullName;
                        break;
                    }
                }

                microphones.Add(new MicrophoneOption(i, name));
            }

            return microphones;
        }

        /// <summary>Etkin kayıt aygıtlarının kesilmemiş adlarını döndürür. Okunamazsa liste boş kalır.</summary>
        private static List<string> GetFullDeviceNames()
        {
            var names = new List<string>();

            try
            {
                using (var enumerator = new MMDeviceEnumerator())
                {
                    foreach (MMDevice device in enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
                    {
                        using (device)
                            names.Add(device.FriendlyName);
                    }
                }
            }
            catch (Exception)
            {
                // Tam adlar yalnızca gösterim içindir; okunamazsa kesilmiş adlarla devam edilir.
            }

            return names;
        }

        /// <summary>
        /// Seçilen mikrofonu dinlemeye başlar. Tanıma motoru veya mikrofon açılamazsa istisna fırlatır.
        /// </summary>
        public void Start(string recognizerId, MicrophoneOption microphone)
        {
            if (IsListening)
                return;

            ReleaseEngine();   // önceki dinlemeden kalan motor serbest bırakılır
            captureError = null;

            try
            {
                audioStream = new BufferedAudioStream();

                engine = new SpeechRecognitionEngine(recognizerId);
                engine.LoadGrammar(new DictationGrammar());   // serbest konuşma (dikte)
                engine.SetInputToAudioStream(audioStream,
                    new SpeechAudioFormatInfo(CaptureFormat.SampleRate, AudioBitsPerSample.Sixteen, AudioChannel.Mono));

                engine.SpeechRecognized += Engine_SpeechRecognized;
                engine.SpeechHypothesized += Engine_SpeechHypothesized;
                engine.SpeechRecognitionRejected += Engine_SpeechRecognitionRejected;
                engine.RecognizeCompleted += Engine_RecognizeCompleted;

                audioCapture = new WaveInEvent
                {
                    DeviceNumber = microphone.DeviceNumber,
                    WaveFormat = CaptureFormat,
                    BufferMilliseconds = 100,
                    NumberOfBuffers = 3
                };
                audioCapture.DataAvailable += Capture_DataAvailable;
                audioCapture.RecordingStopped += Capture_RecordingStopped;

                audioCapture.StartRecording();
                engine.RecognizeAsync(RecognizeMode.Multiple);   // durdurulana kadar art arda tanır
                IsListening = true;
            }
            catch
            {
                ReleaseEngine();
                throw;
            }
        }

        /// <summary>Dinlemeyi hemen sonlandırır. Motor durunca Stopped olayı tetiklenir.</summary>
        public void Stop()
        {
            if (!IsListening || engine == null)
                return;

            audioStream?.Complete();
            try
            {
                audioCapture?.StopRecording();
            }
            catch (InvalidOperationException)
            {
            }
            engine.RecognizeAsyncCancel();
        }

        /// <summary>Mikrofondan gelen ses tanıma motoruna aktarılır ve ses düzeyi bildirilir.</summary>
        private void Capture_DataAvailable(object? sender, WaveInEventArgs e)
        {
            audioStream?.Add(e.Buffer, e.BytesRecorded);
            AudioLevelChanged?.Invoke(CalculateLevel(e.Buffer, e.BytesRecorded));
        }

        /// <summary>
        /// Kayıt kendiliğinden durduysa (örneğin mikrofon çıkarıldıysa) ses akışı kapatılır;
        /// akış bitince tanıma motoru da durur ve Stopped olayı hata mesajıyla tetiklenir.
        /// </summary>
        private void Capture_RecordingStopped(object? sender, StoppedEventArgs e)
        {
            if (e.Exception == null)
                return;

            captureError = e.Exception.Message;
            audioStream?.Complete();
        }

        /// <summary>16 bitlik ses örneklerinin en yüksek değerini 0-100 arasına ölçekler.</summary>
        private static int CalculateLevel(byte[] buffer, int count)
        {
            int peak = 0;

            for (int i = 0; i + 1 < count; i += 2)
            {
                int sample = Math.Abs((int)BitConverter.ToInt16(buffer, i));
                if (sample > peak)
                    peak = sample;
            }

            return Math.Min(100, peak * 100 / short.MaxValue);
        }

        private void Engine_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            TextRecognized?.Invoke(new RecognitionEntry(DateTime.Now, e.Result.Text, e.Result.Confidence));
        }

        private void Engine_SpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
        {
            TextHypothesized?.Invoke(e.Result.Text);
        }

        private void Engine_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
        {
            SpeechRejected?.Invoke();
        }

        private void Engine_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
        {
            IsListening = false;
            StopCapture();
            Stopped?.Invoke(e.Error?.Message ?? captureError);
        }

        private void ReleaseEngine()
        {
            SpeechRecognitionEngine? oldEngine = engine;
            engine = null;

            if (oldEngine != null)
            {
                oldEngine.SpeechRecognized -= Engine_SpeechRecognized;
                oldEngine.SpeechHypothesized -= Engine_SpeechHypothesized;
                oldEngine.SpeechRecognitionRejected -= Engine_SpeechRecognitionRejected;
                oldEngine.RecognizeCompleted -= Engine_RecognizeCompleted;

                if (IsListening)
                    oldEngine.RecognizeAsyncCancel();
            }

            StopCapture();   // ses akışı kapanınca motorun okuma iş parçacığı da serbest kalır
            oldEngine?.Dispose();
            IsListening = false;
        }

        /// <summary>Mikrofon kaydını durdurur, kayıt aygıtını ve ses akışını serbest bırakır.</summary>
        private void StopCapture()
        {
            BufferedAudioStream? stream = audioStream;
            WaveInEvent? capture = audioCapture;
            audioStream = null;
            audioCapture = null;

            stream?.Complete();

            if (capture != null)
            {
                capture.DataAvailable -= Capture_DataAvailable;
                capture.RecordingStopped -= Capture_RecordingStopped;
                try
                {
                    capture.StopRecording();
                }
                catch (InvalidOperationException)
                {
                }
                capture.Dispose();
            }

            stream?.Dispose();
        }

        public void Dispose()
        {
            ReleaseEngine();
        }

        /// <summary>
        /// Mikrofondan parça parça gelen sesi biriktirir; tanıma motoru bu akıştan okur.
        /// Ses yokken okuma bekler, akış kapatılınca okuma 0 döndürür ve motor durur.
        /// </summary>
        private sealed class BufferedAudioStream : Stream
        {
            private readonly BlockingCollection<byte[]> chunks = new BlockingCollection<byte[]>(100);
            private byte[]? currentChunk;
            private int currentOffset;

            public void Add(byte[] buffer, int count)
            {
                if (count <= 0)
                    return;

                var copy = new byte[count];
                Buffer.BlockCopy(buffer, 0, copy, 0, count);
                try
                {
                    if (!chunks.IsAddingCompleted)
                        chunks.TryAdd(copy);
                }
                catch (InvalidOperationException)
                {
                    // Akış bu sırada kapatıldıysa gelen ses yok sayılır.
                }
            }

            public void Complete()
            {
                try
                {
                    if (!chunks.IsAddingCompleted)
                        chunks.CompleteAdding();
                }
                catch (InvalidOperationException)
                {
                    // Akış zaten kapatılmış.
                }
            }

            /// <summary>
            /// İstenen bayt sayısı dolana kadar bekler. Tanıma motoru eksik okumayı sesin sonu saydığı için
            /// yalnızca akış kapatıldığında istenenden az (en sonunda 0) bayt döndürülür.
            /// </summary>
            public override int Read(byte[] buffer, int offset, int count)
            {
                int total = 0;

                while (total < count)
                {
                    if (currentChunk == null || currentOffset >= currentChunk.Length)
                    {
                        try
                        {
                            currentChunk = chunks.Take();   // ses gelene kadar bekler
                            currentOffset = 0;
                        }
                        catch (InvalidOperationException)
                        {
                            break;   // akış kapatıldı
                        }
                    }

                    int bytesToCopy = Math.Min(count - total, currentChunk.Length - currentOffset);
                    Buffer.BlockCopy(currentChunk, currentOffset, buffer, offset + total, bytesToCopy);
                    currentOffset += bytesToCopy;
                    total += bytesToCopy;
                }

                return total;
            }

            public override bool CanRead => true;
            public override bool CanSeek => false;
            public override bool CanWrite => false;

            // Tanıma motoru, canlı (sonu belli olmayan) bir akışta bile uzunluğu ve konumu sorar,
            // Seek çağırır. İstisna fırlatmak dinlemeyi başlatmayı engeller; -1 "uzunluk bilinmiyor" demektir.
            public override long Length => -1;
            public override long Position
            {
                get => 0;
                set { }
            }

            public override void Flush() { }
            public override long Seek(long offset, SeekOrigin origin) => 0;
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    Complete();
                    chunks.Dispose();
                }
                base.Dispose(disposing);
            }
        }
    }
}
