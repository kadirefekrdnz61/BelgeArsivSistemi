namespace Proje.Models
{
    public class BelgeEtiket
    {
        public int BelgeId { get; set; }

        public Belge Belge { get; set; } = null!;

        public int  EtiketId { get; set; }

        public Etiket Etiket { get; set; } = null!;
    }
}
