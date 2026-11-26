namespace YMH219_SpeechApp
{
    /// <summary>
    /// Bilgisayarda yüklü bir konuşma tanıma motoru. Tanıma dili seçim kutusunda gösterilir.
    /// </summary>
    public class RecognizerOption
    {
        public string Id { get; }

        /// <summary>Motorun tanıdığı dil, örneğin "en-US".</summary>
        public string CultureName { get; }

        public string Description { get; }

        public RecognizerOption(string id, string cultureName, string description)
        {
            Id = id;
            CultureName = cultureName;
            Description = description;
        }

        public override string ToString()
        {
            return CultureName + " - " + Description;
        }
    }
}
