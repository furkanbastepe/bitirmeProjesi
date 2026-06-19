using System.Collections.Generic;

namespace OkulVeri
{
    // Bir bölümü temsil eder. Bir bölüm bir fakülteye bağlıdır ve birden çok öğrencisi olabilir.
    public partial class Bolum
    {
        public Bolum()
        {
            this.Ogrenciler = new HashSet<Ogrenci>();
        }

        public int BolumId { get; set; }
        public string Ad { get; set; }
        public int FakulteId { get; set; }

        // Bağlı olduğu fakülte
        public virtual Fakulte Fakulte { get; set; }
        // Bu bölümdeki öğrenciler
        public virtual ICollection<Ogrenci> Ogrenciler { get; set; }
    }
}
