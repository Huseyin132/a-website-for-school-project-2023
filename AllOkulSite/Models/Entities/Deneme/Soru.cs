namespace AllOkulSite
{
    public class DenemeSorusu:IEntity
    {
        public int Id{ get; set; }
        public int DenemeBolumId  { get; set; }
        public int DenemeId { get; set; }
        public int CevapFormId { get; set; }
        public int KonuId { get; set; }
        public string DogruCevap { get; set; }

    }

    public class DenemeSoruCevabı:IEntity
    {
        public int Id { get; set; }
        public int DenemeOgranciFormId { get; set; }
        public int KonuId { get; set; }
        public string Konuadi { get; set; }
        public int DenemeSorusuId { get; set; }
        public int DenemeId { get; set; }
        public int OgrenciId { get; set; }
        public string Cevap { get; set; }
        public string Durum { get; set; }


    }
}
