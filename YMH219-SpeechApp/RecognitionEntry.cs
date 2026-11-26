using System;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Mikrofondan tanınan tek bir ifade: zamanı, metni ve tanıma motorunun güven değeri.
    /// </summary>
    public class RecognitionEntry
    {
        public DateTime Timestamp { get; }
        public string Text { get; }

        /// <summary>Tanıma motorunun 0 ile 1 arasındaki güven değeri.</summary>
        public float Confidence { get; }

        public RecognitionEntry(DateTime timestamp, string text, float confidence)
        {
            Timestamp = timestamp;
            Text = text;
            Confidence = confidence;
        }

        /// <summary>Örnek: "[14:05:12] hello world (güven %87)"</summary>
        public override string ToString()
        {
            int percent = (int)Math.Round(Confidence * 100);
            return string.Format("[{0:HH:mm:ss}] {1} (güven %{2})", Timestamp, Text, percent);
        }
    }
}
