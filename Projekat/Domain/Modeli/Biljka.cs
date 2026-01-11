using Domain.Enumeracije;
using System.Security.Cryptography;

namespace Domain.Modeli
{
    public class Biljka
    {
        public Guid Id { get; set; }
        public string OpstiNaziv { get; set; } = string.Empty;
        public double JacinaUlja { get; set; }
        public string LatinskiNaziv { get; set; } = string.Empty;
        public string ZemljaOriginalnogPorekla { get; set; } = string.Empty;
        public StanjeBiljke StanjeBiljke { get; set; }

        public static string Header()
        {
            return $@"| {"Opsti Naziv",-22} | {"Latinski naziv",-22} | {"Jacina ulja",-10} | {"Zemlja originalnog porekla",-22} | {"Stanje biljke",-12}" + 
                "\n--------------------------------------------------------------------------------------------------------------------";
        }

        public override string ToString()
        {
            return $@"| {OpstiNaziv,-22} | {LatinskiNaziv,-22} | {JacinaUlja,-10} | {ZemljaOriginalnogPorekla,-22} | {StanjeBiljke,-12}";

        }
    }
}
