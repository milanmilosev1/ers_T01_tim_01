using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IAmbalazaRepozitorijum
    {
        bool Dodaj(Ambalaza ambalaza);
        bool Ukloni(Ambalaza ambalaza);
        bool Izmeni(Ambalaza izmenjenaAmbalaza);
        Ambalaza? PronadjiPoId(Guid id);
        ICollection<Ambalaza> PronadjiSve();
        ICollection<Ambalaza> PronadjiPoStatusu(StatusPosiljke status);
        bool ParfemJeVecSpakovan(Guid id);
        ICollection<Ambalaza> PronadjiSveDostupneZaSkladiste(Guid id, int maxZaSlanje);
        Ambalaza? PronadjiPrvuSpakovanu();
    }
}
