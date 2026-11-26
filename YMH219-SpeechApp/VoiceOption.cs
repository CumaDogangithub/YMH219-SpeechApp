namespace YMH219_SpeechApp
{
    /// <summary>
    /// Bilgisayarda yüklü bir okuma sesi. Ses seçim kutusunda gösterilir.
    /// </summary>
    public class VoiceOption
    {
        public string Name { get; }

        /// <summary>Sesin dili, örneğin "en-US".</summary>
        public string CultureName { get; }

        public VoiceOption(string name, string cultureName)
        {
            Name = name;
            CultureName = cultureName;
        }

        public override string ToString()
        {
            return Name + " (" + CultureName + ")";
        }
    }
}
