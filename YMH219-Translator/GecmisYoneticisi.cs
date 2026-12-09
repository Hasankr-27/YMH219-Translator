using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_Translator
{
    // Çeviri geçmişini (List<CeviriKaydi>) yöneten ve JSON'a kaydeden sınıf
    public class GecmisYoneticisi
    {
        private const int MaksimumKayit = 100;   // dosya sonsuza kadar büyümesin
        private readonly List<CeviriKaydi> kayitlar = new List<CeviriKaydi>();

        // C:\Users\...\AppData\Roaming\YMH219-Translator\gecmis.json
        public string DosyaYolu { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-Translator", "gecmis.json");

        private static readonly JsonSerializerOptions jsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public IReadOnlyList<CeviriKaydi> Kayitlar => kayitlar;

        public CeviriKaydi Ekle(string kaynakKod, string hedefKod, string kaynakMetin, string ceviriMetni)
        {
            var kayit = new CeviriKaydi
            {
                KaynakKod = kaynakKod,
                HedefKod = hedefKod,
                KaynakMetin = kaynakMetin,
                CeviriMetni = ceviriMetni
            };

            kayitlar.Add(kayit);
            if (kayitlar.Count > MaksimumKayit)
                kayitlar.RemoveAt(0);   // en eskisini sil

            return kayit;
        }

        public void Temizle() => kayitlar.Clear();

        // En yeni en üstte
        public List<CeviriKaydi> EnYenidenEskiye()
        {
            return kayitlar.OrderByDescending(k => k.Zaman).ToList();
        }

        public void Kaydet()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);

            string json = JsonSerializer.Serialize(kayitlar, jsonAyarlari);

            // Önce geçici dosyaya yaz, sonra asıl dosyanın yerine koy
            string gecici = DosyaYolu + ".tmp";
            File.WriteAllText(gecici, json, Encoding.UTF8);
            File.Move(gecici, DosyaYolu, overwrite: true);
        }

        // Dosya yoksa false döner (ilk açılış)
        public bool Yukle()
        {
            if (!File.Exists(DosyaYolu))
                return false;

            string json = File.ReadAllText(DosyaYolu, Encoding.UTF8);

            try
            {
                var yuklenen = JsonSerializer.Deserialize<List<CeviriKaydi>>(json, jsonAyarlari) ?? new List<CeviriKaydi>();
                kayitlar.Clear();
                kayitlar.AddRange(yuklenen.Where(k => k != null));
                return true;
            }
            catch (JsonException)
            {
                string yedek = DosyaYolu + $".bozuk_{DateTime.Now:yyyyMMdd_HHmmss}";
                File.Copy(DosyaYolu, yedek, overwrite: true);
                kayitlar.Clear();
                throw new InvalidDataException("Geçmiş dosyası bozuk olduğu için okunamadı.\nYedeği alındı:\n" + yedek);
            }
        }
    }
}