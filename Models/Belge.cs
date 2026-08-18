using System;
using System.Collections.Generic;

namespace Proje.Models
{
    public class Belge
    {
        public int Id { get; set; }
        public string Baslik {  get; set; }
        public string Aciklama { get; set; }
    
        public DateTime KayitTarihi {  get; set; } = DateTime.Now;

        public string KayitNumarasi { get; set; } = string.Empty; // Evrak Takip No 
        public string Gonderici { get; set; } = string.Empty;     // Dış kurum veya kişi adı
        public string AliciBirim { get; set; } = string.Empty;     // Hedef birim
        public string IslemDurumu { get; set; } = string.Empty;    

        public int BelgeId {  get; set; }

        public BelgeTuru BelgeTUru { get; set; } = null!;

        public int BirimId { get; set; }
        public Birim Birim { get; set; } = null!;

        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; } = null!;

        public List<BelgeVersiyon> Versiyonlar { get; set; } = new();     // Tüm geçmiş sürümleri 
        public List<BelgeEtiket> BelgeEtiketleri { get; set; } = new();   // Bağlı olduğu etiketler 
        public List<IslemGecmisi> IslemGecmisleri { get; set; } = new();   
    }
}
