using System.Data.Entity;

namespace OkulVeri
{
    // Veritabanı bağlantısını ve tabloları (DbSet) temsil eden sınıf.
    // base("name=OkulContext") -> App.config içindeki "OkulContext" bağlantı dizesini kullanır.
    public partial class OkulContext : DbContext
    {
        public OkulContext()
            : base("name=OkulContext")
        {
        }

        public virtual DbSet<Fakulte> Fakulteler { get; set; }
        public virtual DbSet<Bolum> Bolumler { get; set; }
        public virtual DbSet<Ogrenci> Ogrenciler { get; set; }
    }
}
