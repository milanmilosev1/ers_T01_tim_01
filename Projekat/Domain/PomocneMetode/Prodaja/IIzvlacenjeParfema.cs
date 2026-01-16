using Domain.Servisi;

namespace Domain.PomocneMetode.Prodaja
{
    public interface IIzvlacenjeParfema
    {
        public List<Guid> IzvuciParfeme(Guid parfemId, int kolicina);

        
    }
}
