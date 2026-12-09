using System.Speech.Synthesis;

namespace YMH219_Translator
{
    // Çevrilen metni sesli okuyan sınıf
    public class SesliOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer synth = new SpeechSynthesizer();

        public event Action? DurumDegisti;

        public bool Okuyor => synth.State != SynthesizerState.Ready;

        public SesliOkuyucu()
        {
            synth.SetOutputToDefaultAudioDevice();   // ses aygıtı yoksa hata fırlatır
            synth.StateChanged += (s, e) => DurumDegisti?.Invoke();
        }

        // Dile uygun yüklü ses varsa onu kullanır. Bulduysa true, varsayılan sesle okuyorsa false döner.
        public bool Oku(string metin, string dilKodu)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Okunacak çeviri yok.");

            synth.SpeakAsyncCancelAll();

            var ses = synth.GetInstalledVoices()
                           .Where(v => v.Enabled)
                           .FirstOrDefault(v => v.VoiceInfo.Culture.TwoLetterISOLanguageName == dilKodu);

            if (ses != null)
                synth.SelectVoice(ses.VoiceInfo.Name);

            synth.SpeakAsync(metin);
            return ses != null;
        }

        public void Durdur()
        {
            synth.SpeakAsyncCancelAll();
        }

        public void Dispose()
        {
            synth.Dispose();
        }
    }
}