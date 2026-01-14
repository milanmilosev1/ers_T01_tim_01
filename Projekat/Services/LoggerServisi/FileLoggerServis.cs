using Domain.Enumeracije;
using Domain.Konstante;
using System.Globalization;

namespace Services.LoggerServisi
{
    public class FileLoggerServis
    {
        private string _putanja = Konstante.LogFilePutanja;

        public bool EvidentirajDogadjaj(TipEvidencije tip, string poruka)
        {
            try
            {
                string datum = DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
                using StreamWriter sw = new(_putanja, append: true);
                sw.Write($"[{tip}]: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)} - {poruka}\n");

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
