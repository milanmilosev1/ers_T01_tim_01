using Database.BazaPodataka;
using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Database.Repozitorijumi
{
    public class BiljkaRepozitorijum(JsonBazaPodataka jsonBazaPodataka) : IBiljkaRepozitorijum
    {
        private readonly IBazaPodataka _bazaPodataka = jsonBazaPodataka;
        
        public void DodajBiljku(Biljka biljka)
        {
            Biljka pronadjena = PronadjiPoId(biljka.Id);
            if(biljka.Id == pronadjena.Id)
            {
                Console.WriteLine("Biljka sa istim ID-jem vec postoji!");
                return;
            }
            _bazaPodataka.Tabele.Biljke.Add(biljka);
            Console.WriteLine($"Biljka uspesno dodata! ID: {biljka.Id}");
        }

        public Biljka PronadjiPoId(Guid id)
        {
            return _bazaPodataka.Tabele.Biljke.FirstOrDefault(x => x.Id == id) ?? new Biljka();
        }

        public void PromeniJacinuAromaticnihUlja(Biljka biljka, float procenat)
        {
            biljka.JacinaUlja *= procenat;
        }

        public void UberiBiljku(Biljka biljka)
        {
            Biljka pronadjena = PronadjiPoId(biljka.Id);
            if (biljka.Id == pronadjena.Id)
            {
                _bazaPodataka.Tabele.Biljke.Remove(biljka);
                Console.WriteLine("Biljka uspesno ubrana!");
                return;
            }
            Console.WriteLine($"Biljka sa ID-jem {biljka.Id} nije pronadjena!");
        }
    }
}
