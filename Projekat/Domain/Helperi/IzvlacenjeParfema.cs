using Domain.Servisi;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Domain.Helperi
{
    public static class IzvlacenjeParfema
    {
        public static List<Parfem> IzvuciParfeme(
            string tipParfema,
            int kolicina,
            int kolicinaUml,
            ISkladistenjeServis skladiste,
            IParfemRepozitorijum parfemRepo)
        {
            var ambalaze = skladiste.PosaljiAmbalaze(tipParfema, kolicina, kolicinaUml);

            List<Parfem> prikupljeni = [];

            foreach (var amb in ambalaze)
            {
                foreach (var id in amb.IDParfemaLista)
                {
                    if (prikupljeni.Count >= kolicina) break;

                    var parfem = parfemRepo.PronadjiPoId(id);
                    if (parfem != null)
                    {
                        prikupljeni.Add(parfem);
                    }
                }

                if (prikupljeni.Count >= kolicina) break;
            }

            return prikupljeni;
        }
    }
}