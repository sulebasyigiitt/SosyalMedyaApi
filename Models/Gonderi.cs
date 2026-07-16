using System.ComponentModel.DataAnnotations;

namespace SosyalMedyaApi.Models
{
    public class Gonderi
    {
        public int Id { get; set; }

        [Required]
        public string KullaniciAdi { get; set; }

        [Required]
        [StringLength(280)]
        public string Icerik { get; set; }

        public DateTime Tarih { get; set; }

        public int BegeniSayisi { get; set; }
    }
}
