using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IParfemRepozitorijum
    {
        Parfem? PronadjiPoId(Guid id);
        ICollection<Parfem> PronadjiSve();
        bool DodajParfem(Parfem parfem);
        bool UkloniParfem(Parfem parfem);
        bool IzmeniParfem(Parfem izmenjenParfem);
        Parfem? PronadjiPoSerijskomBroju(string serijskiBroj);
    }
}
