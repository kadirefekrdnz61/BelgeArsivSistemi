namespace Proje.DTOs
{
    public class KullaniciCreateDto
    {
        public string Name { get; set; }
        public string Eposta { get; set; }
        public string? Sifre { get; set; } // Şifre alanını DTO ile güvenli şekilde alıyoruz
        public int BirimId { get; set; }
        public int RolId { get; set; }
        public bool AktifMi { get; set; } = true;
    }
}