namespace Domain.Konstante
{
    public static class Konstante
    {
        public static string DbFileName = Path.Combine("../../../../db.json");
        public static string LogFilePutanja = Path.Combine("../../../../log.txt");
        public const int CenaManjegPakovanja = 2000;
        public const int CenaVecegPakovanja = 3000;
        public static Guid IdDistributivnogCentra = Guid.Parse("3e8b2a9f-5c6d-4f1a-9e2b-7d4a6c8f1b23");
        public static Guid IdMagacinskogCentra = Guid.Parse("277a3178-d6c3-48e4-9a4a-1a4250a45fd8");
        public const int MaxAmbalazaDistributivnogCentra = 3;
        public const int MaxAmbalazaMagacinskogCentra = 1;
        public const int DistributivniCentarCooldown = 500;
        public const int MagacinskiCentarCooldown = 2500;
    }
}
