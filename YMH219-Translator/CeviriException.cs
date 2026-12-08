namespace YMH219_Translator
{
    // Çeviri sırasında oluşan, kullanıcıya gösterilebilecek hatalar
    public class CeviriException : Exception
    {
        public CeviriException(string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
        }
    }
}