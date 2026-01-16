using Domain.Modeli;
using Domain.PomocneMetode.Prodaja;

namespace Domain.Helperi
{
    public class UkupnaCena : IUkupnaCena
    {
        public int IzracunajUkupnuCenu(Parfem parfem, int kolicina)
        {
            int cenaPoKomadu = parfem.NetoKolicina == 150
                ? Konstante.Konstante.CenaManjegPakovanja
                : Konstante.Konstante.CenaVecegPakovanja;

            return cenaPoKomadu * kolicina;
        }
    }
}
