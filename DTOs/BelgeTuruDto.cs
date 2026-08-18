using System.ComponentModel.DataAnnotations;

namespace Proje.DTOs
{
    public class BelgeTuruDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Belge türü adı zorunludur.")]
        [Display(Name = "Belge Türü Adı")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }
    }
}