using System.Net;
using System.Text.Json;

namespace YMH219_Translator
{
    // MyMemory çeviri API'si ile konuşan servis sınıfı
    public class CeviriServisi
    {
        // HttpClient bir kez oluşturulup tekrar kullanılır (her istekte yenisi açılmaz)
        private static readonly HttpClient http = new HttpClient
        {
            BaseAddress = new Uri("https://api.mymemory.translated.net/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public const int MaksimumUzunluk = 500;   // ücretsiz servisin tek istekte kabul ettiği sınıra yakın

        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            // 1) Girdi kontrolü
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Çevrilecek metin boş olamaz.");
            if (kaynakDil == hedefDil)
                throw new ArgumentException("Kaynak ve hedef dil aynı olamaz.");
            if (metin.Length > MaksimumUzunluk)
                throw new ArgumentException($"Metin en fazla {MaksimumUzunluk} karakter olabilir.");

            // 2) İstek adresi: get?q=...&langpair=tr|en  (özel karakterler kodlanır)
            string adres = $"get?q={Uri.EscapeDataString(metin)}" +
                           $"&langpair={Uri.EscapeDataString(kaynakDil + "|" + hedefDil)}";

            // 3) Asenkron istek
            HttpResponseMessage cevap;
            try
            {
                cevap = await http.GetAsync(adres);
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriException("Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new CeviriException("Çeviri servisi zamanında yanıt vermedi (zaman aşımı).", ex);
            }

            using (cevap)
            {
                if (!cevap.IsSuccessStatusCode)
                    throw new CeviriException($"Çeviri servisi hata döndürdü: {(int)cevap.StatusCode} {cevap.ReasonPhrase}");

                string json = await cevap.Content.ReadAsStringAsync();
                return JsonCoz(json);
            }
        }

        // JSON cevabından çeviriyi çıkarır
        private static string JsonCoz(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement kok = belge.RootElement;

                int durum = DurumKodu(kok);
                if (durum != 200)
                {
                    string detay = kok.TryGetProperty("responseDetails", out var d) ? d.ToString() : "";

                    if (durum == 429 || detay.Contains("LIMIT", StringComparison.OrdinalIgnoreCase))
                        throw new CeviriException("Günlük ücretsiz çeviri limiti doldu. Daha sonra tekrar deneyin.");

                    throw new CeviriException("Çeviri yapılamadı: " + detay);
                }

                string? sonuc = kok.GetProperty("responseData").GetProperty("translatedText").GetString();
                if (string.IsNullOrWhiteSpace(sonuc))
                    throw new CeviriException("Servis boş bir çeviri döndürdü.");

                // Servis bazen &#39; gibi HTML kodları döndürüyor, onları normal karaktere çevir
                return WebUtility.HtmlDecode(sonuc);
            }
            catch (JsonException ex)
            {
                throw new CeviriException("Servisten gelen cevap okunamadı.", ex);
            }
            catch (KeyNotFoundException ex)
            {
                throw new CeviriException("Servisten beklenmeyen biçimde bir cevap geldi.", ex);
            }
        }

        // responseStatus bazen sayı (200), bazen metin ("403") olarak geliyor
        private static int DurumKodu(JsonElement kok)
        {
            if (!kok.TryGetProperty("responseStatus", out JsonElement s))
                return 0;

            if (s.ValueKind == JsonValueKind.Number)
                return s.GetInt32();

            return int.TryParse(s.GetString(), out int kod) ? kod : 0;
        }
    }
}