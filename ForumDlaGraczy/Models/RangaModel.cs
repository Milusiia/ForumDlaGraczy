using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models
{
    public class RangaModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nazwa { get; set; } = "";

        [StringLength(200)]
        public string? Opis { get; set; }

        public int WymaganaLiczbaPostow { get; set; }

        public virtual ICollection<UzytkownikAplikacjiModel> Uzytkownicy { get; set; }
            = new List<UzytkownikAplikacjiModel>();
    }
}