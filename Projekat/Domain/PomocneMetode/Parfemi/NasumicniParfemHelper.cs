using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.PomocneMetode.Parfemi
{
    public static class NasumicniParfemHelper
    {
        private static readonly Random random = new();

        public static readonly ICollection<string> naziviParfema =
       [
           "Lavanda",
            "Ruzmarin",
            "Bosiljak",
            "Nana",
            "Žalfija",
            "Kamilica",
            "Majčina dušica",
            "Neven",
            "Kantarion",
            "Matičnjak"
       ];

        private static readonly List<int> netoKolicine =
        [
            150, 250
        ];

        public static Parfem GenerisiNasumicniParfem(string naziv, Guid idBiljke)
        {
            var id = Guid.NewGuid();
            return new Parfem
            {
                Id = id,
                Naziv = naziv,
                TipParfema = GenerisiNasumicniTipParfema(),
                NetoKolicina = netoKolicine[random.Next(netoKolicine.Count)],
                SerijskiBroj = GenerisiSerijskiBroj(id),
                IdBiljke = idBiljke,
                RokTrajanja = DateOnly.FromDateTime(
                    DateTime.Now.AddMonths(random.Next(12, 60))
                )
            };
        }

        private static TipParfema GenerisiNasumicniTipParfema()
        {
            var vrednosti = Enum.GetValues(typeof(TipParfema));
            var tip = (TipParfema)vrednosti.GetValue(random.Next(vrednosti.Length))!;
            do
            {
                tip = (TipParfema)vrednosti.GetValue(random.Next(vrednosti.Length))!;
            } while (tip == TipParfema.UNDEFINED);

            return tip;
        }

        private static string GenerisiSerijskiBroj(Guid id)
        {
            return $"PP-2025-{id}";
        }
    }
}
