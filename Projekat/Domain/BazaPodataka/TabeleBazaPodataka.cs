using Domain.Modeli;

namespace Domain.BazaPodataka
{
    public class TabeleBazaPodataka
    {
        public List<Korisnik> Korisnici { get; set; } = [];
        public List<Ambalaza> Ambalaze { get; set; } = [];
        public List<Biljka> Biljke { get; set; } = [];
        public List<Parfem> Parfemi { get; set; } = [];
        public List<Skladiste> Skladista { get; set; } = [];
        public List<FiskalniRacun> Fiskalniracuni { get; set; } = [];
        public TabeleBazaPodataka() { }
    }
}
