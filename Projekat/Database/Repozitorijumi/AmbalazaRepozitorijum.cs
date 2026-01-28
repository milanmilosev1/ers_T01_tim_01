using Domain.BazaPodataka;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Database.Repozitorijumi
{
    public class AmbalazaRepozitorijum(IBazaPodataka bazaPodataka) : IAmbalazaRepozitorijum
    {
        private readonly IBazaPodataka _bazaPodataka = bazaPodataka;
        public bool Dodaj(Ambalaza ambalaza)
        {
            if (PronadjiPoId(ambalaza.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Ambalaze.Add(ambalaza);
            _bazaPodataka.SacuvajPromene();
            return true;
        }

        public bool Izmeni(Ambalaza izmenjenaAmbalaza)
        {
            var pronadjena = PronadjiPoId(izmenjenaAmbalaza.Id);
            if (pronadjena is null)
            {
                return false;
            }
            pronadjena.NazivAmbalaze = izmenjenaAmbalaza.NazivAmbalaze;
            pronadjena.AdresaPosiljaoca = izmenjenaAmbalaza.AdresaPosiljaoca;
            pronadjena.IdSkladista = izmenjenaAmbalaza.IdSkladista;
            pronadjena.StatusPosiljke = izmenjenaAmbalaza.StatusPosiljke;
            pronadjena.IDParfemaLista = izmenjenaAmbalaza.IDParfemaLista;
            _bazaPodataka.SacuvajPromene();// return sacuvaj promene
            return true;    //
        }

        public bool Ukloni(Ambalaza ambalaza)
        {
            if (PronadjiPoId(ambalaza.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Ambalaze.Remove(ambalaza);
            _bazaPodataka.SacuvajPromene();
            return true;
        }

        public Ambalaza? PronadjiPoId(Guid id)
        {
            return _bazaPodataka.Tabele.Ambalaze
                .FirstOrDefault(x => x.Id == id);
        }

        public ICollection<Ambalaza> PronadjiPoStatusu(StatusPosiljke status)
        {
            return _bazaPodataka.Tabele.Ambalaze
                .Where(x => x.StatusPosiljke == status)
                .ToList();
        }

        public ICollection<Ambalaza> PronadjiSve()
        {
            return _bazaPodataka.Tabele.Ambalaze
                .ToList();
        }

        public bool ParfemJeVecSpakovan(Guid id)
        {
            return _bazaPodataka.Tabele.Ambalaze
               .Any(a => a.IDParfemaLista.Contains(id));
        }

    }
}
