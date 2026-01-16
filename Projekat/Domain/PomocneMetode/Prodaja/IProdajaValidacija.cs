using Domain.Modeli;

namespace Domain.PomocneMetode.Prodaja
{
    public interface IProdajaValidacija
    {
        public bool ValidirajProdaju(Parfem parfem, int kolicina, out string poruka);
    }
}
