using System;

namespace Proje.Models
{
    // Bu kısım belgelerin değişimini nereye kaydolduğunu gibi şeyleri tutan bir veritablosu

    public class BelgeVersiyon
    {
        public int Id { get; set; }
        public string Versiyon {  get; set; } = string.Empty; //Sürüm nosu v1.0 gibi

        public string DosyaYolu { get; set; } = string.Empty; //Fiziksel adres

        public DateTime YuklemeTarihi { get; set; } = DateTime.Now; // Yüklendiği zamanki zaman


        public int BelgeId { get; set; } // KÖPRÜ Belge adındaki sınıfa bağlanan bir araç.

        public Belge Belge { get; set; } = null; 

        public int YukleyenId { get; set; }

        public Kullanici YukleyenKullanici { get; set; } = null;
        


        
    }
}
