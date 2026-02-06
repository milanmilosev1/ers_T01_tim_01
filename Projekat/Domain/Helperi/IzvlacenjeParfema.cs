using Domain.Enumeracije;
using Domain.Servisi;

namespace Domain.Helperi
{
    public static class IzvlacenjeParfema
    {
        
        public static List<Guid> IzvuciParfeme(Guid parfemId, string vrstaParfema, int kolicina, int kolicinaUml, ISkladistenjeServis _skladiste)
        {
            List<Guid> prikupljeni = [];

            while (prikupljeni.Count < kolicina)
            {
                var ambalaze = _skladiste.PosaljiAmbalaze(vrstaParfema, kolicina, kolicinaUml);

                if (ambalaze.Count == 0)
                {
                    break;
                }

                foreach (var amb in ambalaze)
                {
                    prikupljeni.AddRange(amb.IDParfemaLista.Where(id => id == parfemId));
                }
            }

            return prikupljeni;
        }
    }
}
