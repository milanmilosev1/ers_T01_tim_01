using Domain.Modeli;

namespace Domain.PomocneMetode.Prodaja
{
    public interface IUkupnaCena
    {
        public int IzracunajUkupnuCenu(Parfem parfem, int kolicina);
    }
}
