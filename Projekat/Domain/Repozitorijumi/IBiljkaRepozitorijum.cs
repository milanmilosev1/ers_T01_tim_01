using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IBiljkaRepozitorijum
    {
        void DodajBiljku(Biljka biljka);
        Biljka PronadjiPoId(Guid id);
        void PromeniJacinuAromaticnihUlja(Biljka biljka, float procenat);
        void UberiBiljku(Biljka biljka);
    }
}
