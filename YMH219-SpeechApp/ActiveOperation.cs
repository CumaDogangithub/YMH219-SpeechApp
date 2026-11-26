namespace YMH219_SpeechApp
{
    /// <summary>
    /// Uygulamada o anda hangi işlemin etkin olduğunu belirtir. Arayüzdeki durum göstergesi buna göre değişir.
    /// </summary>
    public enum ActiveOperation
    {
        /// <summary>Hiçbir işlem çalışmıyor.</summary>
        None,

        /// <summary>Metin sesli okunuyor (Text-to-Speech).</summary>
        Speaking,

        /// <summary>Okuma duraklatıldı.</summary>
        Paused,

        /// <summary>Mikrofon dinleniyor (Speech-to-Text).</summary>
        Listening
    }
}
