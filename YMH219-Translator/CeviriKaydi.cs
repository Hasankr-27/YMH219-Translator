namespace YMH219_Translator
{
    // Geçmişteki tek bir çeviri
    public class CeviriKaydi
    {
        // Set'ler public: JSON'dan geri yüklerken gerekli
        public DateTime Zaman { get; set; } = DateTime.Now;
        public string KaynakKod { get; set; } = "";
        public string HedefKod { get; set; } = "";
        public string KaynakMetin { get; set; } = "";
        public string CeviriMetni { get; set; } = "";

        // Geçmiş listesinde böyle görünür
        public override string ToString()
        {
            string tekSatir = KaynakMetin.Replace("\r", " ").Replace("\n", " ");
            string ozet = tekSatir.Length > 45 ? tekSatir.Substring(0, 42) + "..." : tekSatir;
            return $"[{Zaman:dd.MM HH:mm}]  {KaynakKod} → {HedefKod}   {ozet}";
        }
    }
}