using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.PomocneMetode.Biljke
{
    public static class NasumicnaBiljkaHelper
    {
        private static readonly Random random = new();

        private static readonly List<(string Opsti, string Latinski)> nazivi =
        [
            ("Lavanda", "Lavandula angustifolia"),
            ("Ruzmarin", "Salvia rosmarinus"),
            ("Bosiljak", "Ocimum basilicum"),
            ("Nana", "Mentha spicata"),
            ("Žalfija", "Salvia officinalis"),
            ("Kamilica", "Matricaria chamomilla"),
            ("Majčina dušica", "Thymus serpyllum"),
            ("Neven", "Calendula officinalis"),
            ("Kantarion", "Hypericum perforatum"),
            ("Matičnjak", "Melissa officinalis")
        ];

        private static readonly List<string> zemljePorekla =
        [
            "Srbija",
            "Italija",
            "Francuska",
            "Španija",
            "Grčka",
            "Turska",
            "Maroko",
            "Egipat",
            "Indija",
            "Brazil"
        ];

        public static Biljka GenerisiNasumicnuBiljku()
        {
            var (opstiNaziv, latinskiNaziv) = nazivi[random.Next(nazivi.Count)];

            return new Biljka
            {
                Id = Guid.NewGuid(),
                OpstiNaziv = opstiNaziv,
                LatinskiNaziv = latinskiNaziv,
                ZemljaOriginalnogPorekla = zemljePorekla[random.Next(zemljePorekla.Count)],
                JacinaUlja = 1.0f + (float)random.NextDouble() * 4.0f,
                StanjeBiljke = GenerisiNasumicnoStanje()
            };
        }

        private static StanjeBiljke GenerisiNasumicnoStanje()
        {
            Array vrednosti = Enum.GetValues(typeof(StanjeBiljke));
            return (StanjeBiljke)vrednosti.GetValue(random.Next(vrednosti.Length))!;
        }
    }
}
