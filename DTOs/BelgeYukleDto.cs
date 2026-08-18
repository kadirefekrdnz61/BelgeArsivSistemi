using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Proje.DTOs
{
    public class BelgeYukleDto
    {
        [Required(ErrorMessage = "Başlık alanı zorunludur.")]
        public string Baslik { get; set; } = string.Empty;

        public string Aciklama { get; set; } = string.Empty;

        public string KayitNumarasi { get; set; } = string.Empty;

        public string Gonderici { get; set; } = string.Empty;

        public string AliciBirim { get; set; } = string.Empty;

        public string IslemDurumu { get; set; } = "Yeni";

        [Required(ErrorMessage = "Lütfen bir belge türü seçiniz.")]
        public int BelgeTuruId { get; set; }

        [Required(ErrorMessage = "Lütfen bir birim seçiniz.")]
        public int BirimId { get; set; }

        [Required(ErrorMessage = "Lütfen yüklenecek dosyayı seçiniz.")]
        public IFormFile Dosya { get; set; } = null!;
    }
}