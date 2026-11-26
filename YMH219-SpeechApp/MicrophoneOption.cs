namespace YMH219_SpeechApp
{
    /// <summary>
    /// Bilgisayara bağlı bir kayıt aygıtı (mikrofon). Mikrofon seçim kutusunda gösterilir.
    /// </summary>
    public class MicrophoneOption
    {
        /// <summary>
        /// Windows'un kayıt aygıtına verdiği sıra numarası. Aygıt takılıp çıkarıldıkça değişebilir.
        /// </summary>
        public int DeviceNumber { get; }

        public string Name { get; }

        public MicrophoneOption(int deviceNumber, string name)
        {
            DeviceNumber = deviceNumber;
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
