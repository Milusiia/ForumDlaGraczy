using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models.ViewModels;

public class NowaWiadomoscViewModel
{
    [Required(ErrorMessage = "Wybierz odbiorcę.")]
    [Display(Name = "Odbiorca")]
    public string OdbiorcaId { get; set; } = "";

    [Required(ErrorMessage = "Podaj temat wiadomości.")]
    [StringLength(100, ErrorMessage = "Temat może mieć maksymalnie 100 znaków.")]
    [Display(Name = "Temat")]
    public string Temat { get; set; } = "";

    [Required(ErrorMessage = "Podaj treść wiadomości.")]
    [StringLength(1000, ErrorMessage = "Treść może mieć maksymalnie 1000 znaków.")]
    [Display(Name = "Treść")]
    public string Tresc { get; set; } = "";
}
