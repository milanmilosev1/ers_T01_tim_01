namespace Domain.PomocneMetode.Prerada
{
    public static class ValidacijaUnosa
    {
        public static bool Validiraj(int brojBocica, int netoKolicina)
        {

            if (brojBocica <= 0) return false;

            if (netoKolicina <= 0) return false;

            return true;
        }
    }
}
