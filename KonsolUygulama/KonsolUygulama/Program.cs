using System;
using OkulVeri;

namespace KonsolUygulama
{
    internal class Program
    {
        static void Main()
        {
            // Türkçe karakterler düzgün görünsün
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Veritabanı bağlantısını aç
            using (var db = new OkulContext())
            {
                Console.WriteLine("=== FAKÜLTELER ===");
                foreach (var f in db.Fakulteler)
                    Console.WriteLine($"{f.FakulteId} - {f.Ad}");

                Console.WriteLine("\n=== BÖLÜMLER ===");
                foreach (var b in db.Bolumler)
                    Console.WriteLine($"{b.BolumId} - {b.Ad}  (Fakülte: {b.Fakulte.Ad})");

                Console.WriteLine("\n=== ÖĞRENCİLER ===");
                foreach (var o in db.Ogrenciler)
                    Console.WriteLine($"{o.OgrenciNo} - {o.Ad} {o.Soyad}  (Bölüm: {o.Bolum.Ad})");
            }

            Console.WriteLine("\nÇıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
