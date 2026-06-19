namespace OkulVeri
{
    // Bir öğrenciyi temsil eder. Her öğrenci bir bölüme bağlıdır.
    public partial class Ogrenci
    {
        public int OgrenciId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string OgrenciNo { get; set; }
        public int BolumId { get; set; }

        // Bağlı olduğu bölüm
        public virtual Bolum Bolum { get; set; }
    }
}
