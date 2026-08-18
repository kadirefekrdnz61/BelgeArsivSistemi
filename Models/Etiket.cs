using System.Collections.Generic;

namespace Proje.Models
{
    public class Etiket
    {
        // 1. Birincil Anahtar (Primary Key)
        public int Id { get; set; }

        // 2. Etiketin Adı
        public string Ad { get; set; } = string.Empty;

        public List<BelgeEtiket> BelgeEtiketleri { get; set; } = new();
    }
}
