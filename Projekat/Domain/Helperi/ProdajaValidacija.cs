using Domain.Modeli;
using Domain.PomocneMetode.Prodaja;

namespace Domain.Helperi
{
    public class ProdajaValidacija : IProdajaValidacija
    {
        public bool ValidirajProdaju(Parfem? parfem, int kolicina, out string poruka)
        {
            if (parfem is null)
            {
                poruka = "Parfem ne postoji.";
                return false;
            }

            if (kolicina <= 0)
            {
                poruka = "Količina mora biti veća od nule.";
                return false;
            }

            poruka = "";
            return true;
        }
       
    }
}
