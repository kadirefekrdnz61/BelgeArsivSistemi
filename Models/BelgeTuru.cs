using System.ComponentModel.DataAnnotations;

namespace Proje.Models
{
    public class BelgeTuru
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } = string.Empty;

        public string? Aciklama { get; set; }
    }
}