using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models
{
    public class ZmianaRangiModel
    {
        [Required(ErrorMessage = "Wybierz użytkownika.")]
        [Display(Name = "Użytkownik")]
        public string UzytkownikId { get; set; } = "";

        [Required(ErrorMessage = "Wybierz rangę.")]
        [Display(Name = "Nowa ranga")]
        public int? Ranga { get; set; }
    }
}