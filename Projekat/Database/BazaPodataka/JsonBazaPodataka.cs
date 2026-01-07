using Domain.BazaPodataka;
using Domain.Konstante;
using Newtonsoft.Json;

namespace Database.BazaPodataka
{
    public class JsonBazaPodataka : IBazaPodataka
    {
        public TabeleBazaPodataka Tabele { get; set; }

        public JsonBazaPodataka()
        {
            if (File.Exists(Konstante.DbFileName))
            {
                using StreamReader sr = new(Konstante.DbFileName);
                string json = sr.ReadToEnd();
                Tabele = JsonConvert.DeserializeObject<TabeleBazaPodataka>(json) ?? new();
            }
            else
            {
                Tabele = new();
                SacuvajPromene();
            }
        }

        public bool SacuvajPromene()
        {
            try
            {
                string json = JsonConvert.SerializeObject(Tabele,
                              new JsonSerializerSettings
                              {
                                  ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                                  Formatting = Formatting.Indented
                              });
                using StreamWriter sw = new(Konstante.DbFileName);
                sw.Write(json);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
