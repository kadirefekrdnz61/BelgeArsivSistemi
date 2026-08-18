using System.Collections.Generic;

namespace Proje.Models
{
    public class Rol
    {
        // 1. Birincil Anahtar (Primary Key)
        public int Id { get; set; }

        // 2. Rolün Adı
        public string Ad { get; set; } = string.Empty; // Örn: "Admin", "Birim Personeli", "Evrak Memuru"

        // 3. İlişki / Koleksiyon (Navigation Property)
        // Bu role sahip olan tüm kullanıcıların listesi
        public List<Kullanici> Kullanicilar { get; set; } = new();
    }
}
