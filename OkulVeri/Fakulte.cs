using System.Collections.Generic;

namespace OkulVeri
{
    // Bir fakülteyi temsil eder. Bir fakültenin birden çok bölümü olabilir.
    public partial class Fakulte
    {
        public Fakulte()
        {
            this.Bolumler = new HashSet<Bolum>();
        }

        public int FakulteId { get; set; }
        public string Ad { get; set; }

        // Bu fakülteye bağlı bölümler
        public virtual ICollection<Bolum> Bolumler { get; set; }
    }
}
