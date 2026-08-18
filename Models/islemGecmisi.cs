using System;

namespace Proje.Models
{
    public class IslemGecmisi
    {
        // 1. Birincil Anahtar
        public int Id { get; set; }

        // 2. Yapılan İşlem Detayları
        public string IslemTuru { get; set; } = string.Empty; // Örn: "Goruntuleme", "Indirme", "Guncelleme", "Silme"
        public string Aciklama { get; set; } = string.Empty;  // Örn: "Belgenin v2.0 sürümü indirildi."
        public DateTime Tarih { get; set; } = DateTime.Now;   // İşlemin gerçekleştiği anki tarih/saat

        // 3. İlişki 1: İşlemi KİM Yaptı? (Kullanıcı Bağlantısı)
        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; } = null!;

        // 4. İlişki 2: İşlem HANGİ Belge Üzerinde Yapıldı? (Belge Bağlantısı)
        public int BelgeId { get; set; }
        public Belge Belge { get; set; } = null!;
    }
}
