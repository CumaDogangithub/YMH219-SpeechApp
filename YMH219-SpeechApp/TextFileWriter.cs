using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Tanınan metni ve zaman damgalı tanıma kayıtlarını yerel bir metin dosyasına yazar.
    /// </summary>
    public static class TextFileWriter
    {
        /// <summary>
        /// Dosya yazılamazsa IOException veya UnauthorizedAccessException fırlatır.
        /// </summary>
        public static void Save(string path, string text, IReadOnlyList<RecognitionEntry> entries)
        {
            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("YMH219 SpeechApp - Tanınan Metin");
                writer.WriteLine("Kaydedilme: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                writer.WriteLine(new string('-', 60));
                writer.WriteLine(text.Trim());

                if (entries.Count == 0)
                    return;

                writer.WriteLine();
                writer.WriteLine("Tanıma kayıtları (" + entries.Count + "):");

                foreach (RecognitionEntry entry in entries)
                    writer.WriteLine(entry.ToString());
            }
        }
    }
}
