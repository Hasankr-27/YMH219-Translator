\# Çeviri Uygulaması – C# Windows Forms (MyMemory API)



YMH 219 Nesne Tabanlı Programlama dersi ek uygulama ödevi kapsamında geliştirilmiş, bir çeviri web servisine (API) bağlanarak kullanıcının girdiği metni başka bir dile çeviren Windows Forms uygulamasıdır. İstekler `HttpClient` ile asenkron gönderilir, servisten dönen JSON cevabı `System.Text.Json` ile çözümlenir.



\*\*Öğrenci:\*\* Hasan Kara – 250541015



\## Ekran Görüntüleri



| Çeviri ve geçmiş | İnternet yokken hata mesajı |

|---|---|

| !\[Çeviri](screenshots/ceviri.png) | !\[Hata](screenshots/hata.png) |



\## Kullanılan Teknolojiler ve NuGet Paketleri



\- C#, .NET 8, Windows Forms

\- `HttpClient` – web API çağrısı

\- `async` / `await` – arayüzü dondurmadan asenkron istek

\- `System.Text.Json` – JSON cevabını çözümleme ve geçmişi dosyaya kaydetme

\- \[`System.Speech`](https://www.nuget.org/packages/System.Speech) (8.0.0) – çevrilen metni sesli okuma



\## Kullanılan API



\*\*\[MyMemory Translation API](https://mymemory.translated.net/doc/spec.php)\*\* kullanılmıştır.



\- Ücretsiz ve \*\*API anahtarı gerektirmez\*\*; bu nedenle kaynak kodda ya da depoda gizli bir anahtar bulunmaz.

\- Örnek istek: `https://api.mymemory.translated.net/get?q=Merhaba\&langpair=tr|en`

\- Örnek cevap: `{ "responseData": { "translatedText": "Hello" }, "responseStatus": 200 }`



\## Kurulum ve Çalıştırma



1\. Depoyu klonlayın:

&#x20;  ```

&#x20;  git clone https://github.com/Hasankr-27/YMH219-Translator.git

&#x20;  ```

2\. `.sln` / `.slnx` dosyasını Visual Studio 2022 veya üzeriyle açın. NuGet paketleri otomatik olarak indirilir.

3\. `F5` ile çalıştırın. Uygulama internet bağlantısı gerektirir.



\## Kullanım



1\. Kaynak ve hedef dili seçin (\*\*⇄\*\* ile yer değiştirebilirsiniz).

2\. Metni yazıp \*\*🌐 Çevir\*\* butonuna veya `Ctrl + Enter` tuşlarına basın.

3\. Çeviri sağ kutuda görünür; \*\*📋 Kopyala\*\* ile panoya kopyalayabilir, \*\*🔊 Oku\*\* ile sesli dinleyebilirsiniz.

4\. Her çeviri alttaki \*\*Çeviri Geçmişi\*\* listesine eklenir; listeden bir kayda tıklayınca çeviri tekrar açılır.



\## Özellikler



\- 10 dilli hazır dil listesi (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Portekizce, Rusça, Arapça, Japonca)

\- Asenkron çeviri: istek sürerken arayüz donmaz, aynı anda tekrar istek gönderilmesi engellenir

\- Kaynak/hedef dili ve metinleri tek tıkla yer değiştirme

\- Karakter sayacı (en fazla 500 karakter)

\- Çeviriyi panoya kopyalama

\- Çevrilen metni sesli okuma (hedef dile uygun yüklü ses varsa o kullanılır)

\- Çeviri geçmişi: listeleme, tıklayınca tekrar açma, temizleme

\- Geçmişin JSON dosyasına otomatik kaydedilmesi ve açılışta geri yüklenmesi (`%APPDATA%\\YMH219-Translator\\gecmis.json`)

\- Renkli durum çubuğu ile geri bildirim (çevriliyor / başarılı / uyarı / hata) ve istek süresinin gösterimi

\- Hata yönetimi:

&#x20; - İnternet bağlantısı yoksa veya servise ulaşılamıyorsa anlaşılır mesaj

&#x20; - Zaman aşımı (15 saniye)

&#x20; - Servisin hata kodu döndürmesi ve günlük ücretsiz limitin dolması

&#x20; - Okunamayan / beklenmeyen JSON cevabı

&#x20; - Boş metin, aynı kaynak ve hedef dil, çok uzun metin

&#x20; - Bozuk geçmiş dosyası (yedeklenir, uygulama çalışmaya devam eder)

&#x20; - Ses aygıtı yoksa okuma butonu devre dışı kalır, uygulama çalışmaya devam eder



\## Proje Yapısı



| Sınıf | Görevi |

|---|---|

| `CeviriServisi` | MyMemory API'sine asenkron istek atar, JSON cevabını çözümler, hataları `CeviriException` olarak bildirir |

| `CeviriException` | Kullanıcıya gösterilebilecek çeviri/ağ hataları |

| `Dil` | Dil kodu ve adı; hazır dil listesi |

| `CeviriKaydi` | Geçmişteki tek bir çeviri (zaman, diller, metinler) |

| `GecmisYoneticisi` | `List<CeviriKaydi>` koleksiyonunu yönetir, JSON'a kaydeder ve yükler |

| `SesliOkuyucu` | `SpeechSynthesizer` ile çevrilen metni okur |

| `Form1` | Arayüz, kullanıcı etkileşimi ve geri bildirim |



Çeviri işlemi arayüzden ayrı olarak `CeviriServisi` sınıfında kapsüllenmiştir. `HttpClient` her istekte yeniden oluşturulmaz, tek bir örnek tekrar kullanılır.



\## Bilinen Sınırlamalar



\- Uygulama internet bağlantısı olmadan çeviri yapamaz (bu durumda hata mesajı gösterilir).

\- MyMemory'nin ücretsiz kullanımında tek istekte yaklaşık 500 karakter ve günlük kelime limiti vardır.

\- Çeviri kalitesi servise bağlıdır; uzun ve karmaşık cümlelerde hatalı çeviriler olabilir.

\- Sesli okuma Windows'ta yüklü seslere bağlıdır; hedef dilde ses yüklü değilse varsayılan (genellikle İngilizce) sesle okunur.

\- Geçmişte en fazla 100 kayıt tutulur; daha eski kayıtlar otomatik silinir.

\- Uygulama Windows'a özeldir (x64).

