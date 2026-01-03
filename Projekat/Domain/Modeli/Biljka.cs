using Domain.Enumeracije;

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
    }
}
