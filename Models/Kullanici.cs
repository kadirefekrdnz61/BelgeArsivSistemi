using System.Collections.Generic;

namespace Proje.Models
{
    public class Kullanici
    {
        
        public int Id { get; set; }

        
        public string Name { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string ParolaHash { get; set; } = string.Empty; 
        public bool AktifMi { get; set; } = true;             

        
        public int RolId { get; set; }
        public Rol Rol { get; set; } = null!;

        // 4. Birim İlişkisi 
        public int? BirimId { get; set; }
        public Birim? Birim { get; set; }

        // 5. İlişkili Listeler 
        public List<Belge> Belgeler { get; set; } = new();
        public List<BelgeVersiyon> BelgeVersiyonlari { get; set; } = new();
        public List<IslemGecmisi> IslemGecmisleri { get; set; } = new();
    }
}
