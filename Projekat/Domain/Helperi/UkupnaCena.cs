using Domain.Modeli;

namespace Domain.Helperi
{
    public static class UkupnaCena
    {
        public static int IzracunajUkupnuCenu(Parfem parfem, int kolicina)
        {
            int cenaPoKomadu = parfem.NetoKolicina == 150
                ? Konstante.Konstante.CenaManjegPakovanja
                : Konstante.Konstante.CenaVecegPakovanja;


            return cenaPoKomadu * kolicina;
        }
    }
}
