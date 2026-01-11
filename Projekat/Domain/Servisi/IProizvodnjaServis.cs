using Domain.Modeli;

namespace Domain.Servisi
{
    public interface IProizvodnjaServis
    {
        bool PosadiBiljku();
        bool PromeniJacinuUlja(Guid id, float procenat);
        bool UberiBiljku(Guid id);
        ICollection<Biljka> PregledStanjaBiljaka();
    }
}
