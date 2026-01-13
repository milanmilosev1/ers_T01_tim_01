using System.Globalization;
using Domain.Enumeracije;
using Domain.Servisi;

namespace Services.LoggerServisi
{
    public class FileLoggerServis(string putanja = "log.txt") : ILoggerServis
    {
        private string _putanja = putanja;

        public bool EvidentirajDogadjaj(TipEvidencije tip, string poruka)
        {
            try
            {
                using StreamWriter sw = new(_putanja, append: true);
                sw.Write($"[{DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)}]: {poruka}\n");

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
