namespace YMH219_Translator
{
    // Bir dil: API'nin kullandığı kod (tr, en...) ve ekranda görünen ad
    public class Dil
    {
        public string Kod { get; }
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        // ComboBox'ta böyle görünür
        public override string ToString() => $"{Ad} ({Kod})";

        // Hazır dil listesi
        public static readonly IReadOnlyList<Dil> Tumu = new List<Dil>
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("pt", "Portekizce"),
            new Dil("ru", "Rusça"),
            new Dil("ar", "Arapça"),
            new Dil("ja", "Japonca")
        };
        // Koda göre dili bulur (geçmişten açarken lazım)
        public static Dil? Bul(string kod) => Tumu.FirstOrDefault(d => d.Kod == kod);
    }
}