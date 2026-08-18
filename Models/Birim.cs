using System.Collections.Generic;

namespace Proje.Models
{
    public class Birim
    {
        // 1. Birincil Anahtar 
        public int Id { get; set; }

        // 2. Birimin Adı
        public string Ad { get; set; } = string.Empty; 

        // 3. İlişkiler 

        // a) Bu birimde çalışan kullanıcıların listesi
        public List<Kullanici> Kullanicilar { get; set; } = new();

        // b) Bu birime ait olan belgelerin listesi
        public List<Belge> Belgeler { get; set; } = new();

    }
}
