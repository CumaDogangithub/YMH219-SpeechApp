# YMH219-SpeechApp

Ses ve metin arasında iki yönlü dönüşüm yapan bir Windows Forms uygulaması. Yazılan metni sesli okur (Text-to-Speech) ve mikrofondan alınan konuşmayı metne çevirir (Speech-to-Text).

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET, Windows Forms
- [System.Speech](https://www.nuget.org/packages/System.Speech/): Windows'un konuşma altyapısını (SAPI) kullanan .NET kütüphanesi
  - `SpeechSynthesizer` ile metin okuma
  - `SpeechRecognitionEngine` ile konuşma tanıma
- [NAudio](https://www.nuget.org/packages/NAudio/): ses aygıtlarına erişim kütüphanesi
  - Bağlı mikrofonları listeleme ve seçilen mikrofondan ses kaydetme (System.Speech yalnızca varsayılan mikrofonu dinleyebilir)

## Gereksinimler

- Windows ve Visual Studio (.NET masaüstü geliştirme iş yükü)
- Okuma için hoparlör veya kulaklık ve Windows'ta yüklü en az bir okuma sesi
- Tanıma için mikrofon ve Windows'ta yüklü bir konuşma tanıma motoru

Windows'un masaüstü konuşma tanıma motoru Türkçeyi desteklemez. Tanıma, yüklü dillerden biriyle (genellikle İngilizce) yapılır. Listede tanıma dili yoksa **Ayarlar > Saat ve dil > Dil ve bölge** bölümünden İngilizce (ABD) dili "Konuşma tanıma" özelliğiyle eklenmelidir.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADI/YMH219-SpeechApp.git
   ```
2. `YMH219-SpeechApp.sln` dosyasını Visual Studio ile açın.
3. NuGet paketleri ilk derlemede kendiliğinden geri yüklenir. Yüklenmezse çözüme sağ tıklayıp **Restore NuGet Packages** seçin.
4. **F5** ile çalıştırın.

## Kullanım

### Metinden sese

1. **Ses** listesinden bir ses seçin ve **Hız** çubuğunu ayarlayın.
2. Metni yazıp **Başlat** düğmesine basın. Okunan sözcük metin içinde seçili gösterilir.
3. **Duraklat** ile okumayı bekletin, **Devam Et** ile sürdürün, **Durdur** ile sonlandırın.
4. **Temizle** metin alanını boşaltır.

### Sesten metne

1. **Tanıma dili** listesinden bir dil seçin.
2. **Mikrofon** listesinden kullanılacak mikrofonu seçin. Açılışta Windows'un varsayılan mikrofonu seçilidir. Liste her açıldığında yenilenir; sonradan takılan mikrofon da görünür.
3. **Dinlemeyi Başlat** düğmesine basın ve seçili dilde konuşun. **Mikrofon düzeyi** çubuğu hareket ediyorsa doğru mikrofon dinleniyordur.
4. Tanınan ifadeler metin alanına eklenir ve zaman damgasıyla listelenir.
5. **Dinlemeyi Durdur** ile dinlemeyi sonlandırın.
6. **Metni Kaydet (.txt)** ile tanınan metni dosyaya kaydedin.

## Temel Özellikler

- Metin kutusundaki metni sesli okuma
- Başlat, Duraklat / Devam Et, Durdur ve Temizle işlevleri
- Mikrofondan alınan konuşmayı metin alanına aktarma
- Etkin işlemi gösteren renkli durum göstergesi: hazır, metin okunuyor, okuma duraklatıldı, mikrofon dinleniyor
- Mikrofon, hoparlör veya konuşma servisine erişilemediğinde anlaşılır hata mesajı; uygulama kapanmaz
- Ses seçimi ve okuma hızı ayarı
- Mikrofon seçimi: bağlı mikrofonlar listelenir, dinleme seçilen mikrofondan yapılır
- Okuma sırasında okunan sözcüğün vurgulanması
- Mikrofon ses düzeyi göstergesi ve tanıma sürerken geçici metin
- Tanıma sonuçlarının zaman damgası ve güven değeriyle listelenmesi
- Tanınan metni `.txt` dosyasına kaydetme

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `Form1.cs` | Arayüz olayları ve durum göstergesi |
| `SpeechSynthesisService.cs` | Metin okuma: ses listesi, başlat, duraklat, sürdür, durdur |
| `SpeechRecognitionService.cs` | Konuşma tanıma: tanıma dilleri, mikrofonlar, dinlemeyi başlat ve durdur |
| `ActiveOperation.cs` | Etkin işlem türleri |
| `VoiceOption.cs` | Ses listesindeki bir ses |
| `RecognizerOption.cs` | Tanıma dili listesindeki bir motor |
| `MicrophoneOption.cs` | Mikrofon listesindeki bir kayıt aygıtı |
| `RecognitionEntry.cs` | Tanınan tek bir ifade (zaman, metin, güven) |
| `TextFileWriter.cs` | Tanınan metni dosyaya yazar |

## Ekran Görüntüleri

![Metin okunurken](screenshots/tts.png)

![Mikrofon dinlenirken](screenshots/stt.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Konuşma tanıma Türkçe çalışmaz; Windows'un desteklediği dillerden biri gerekir.
- Metin, seçilen sesin diliyle okunur. Türkçe metin İngilizce bir sesle okunduğunda telaffuz bozuk olur.
- Okuma ve dinleme aynı anda çalışmaz; biri etkinken diğerinin düğmeleri kapalıdır.
- Serbest konuşma (dikte) tanımada doğruluk mikrofon kalitesine ve ortam gürültüsüne bağlıdır.
- Ses ve hız, okuma sürerken değiştirilemez; bir sonraki okumada geçerli olur.
- Mikrofon, dinleme sürerken değiştirilemez; önce dinleme durdurulmalıdır.
- Uygulama yalnızca Windows'ta çalışır; System.Speech diğer işletim sistemlerini desteklemez.

## Öğrenci

Cuma Doğan 250542003