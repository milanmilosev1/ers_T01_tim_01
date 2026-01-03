using Domain.BazaPodataka;
using Newtonsoft.Json;

namespace Database.BazaPodataka
{
    public class JsonBazaPodataka : IBazaPodataka
    {
        public TabeleBazaPodataka Tabele { get; set; }

        public JsonBazaPodataka()
        {
            try
            {
                if (File.Exists("db.json"))
                {
                    using StreamReader sr = new("db.json");
                    string json = sr.ReadToEnd();
                    Tabele = JsonConvert.DeserializeObject<TabeleBazaPodataka>(json) ?? new();
                }
                else
                    Tabele = new();
            }
            catch
            {
                Tabele = new();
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
                using StreamWriter sw = new("db.json");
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
