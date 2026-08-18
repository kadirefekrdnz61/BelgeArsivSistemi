namespace Proje.DTOs
{
    public class KullaniciUpdateDto
    {
        public string Name { get; set; }

        public string Eposta { get; set; }

        public string? Sifre { get; set; }

        public int? BirimId { get; set; }

        public int RolId { get; set; }

        public bool AktifMi { get; set; } = true;

        public int Id { get; set; }
    }
}
