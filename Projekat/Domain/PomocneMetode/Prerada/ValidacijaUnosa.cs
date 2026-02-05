namespace Domain.PomocneMetode.Prerada
{
    public static class ValidacijaUnosa
    {
        public static bool Validiraj(string vrstaParfema, int brojBocica, int netoKolicina)
        {
            if (string.IsNullOrWhiteSpace(vrstaParfema)) return false;

            if (brojBocica <= 0) return false;

            if (netoKolicina <= 0) return false;

            return true;
        }
    }
}
