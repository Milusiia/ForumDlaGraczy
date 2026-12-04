using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models.ViewModels;

public class LogowanieViewModel
{
    [Required(ErrorMessage = "Podaj nazwę użytkownika")]
    [Display(Name = "Nazwa użytkownika")]
    public string NazwaUzytkownika { get; set; } = "";

    [Required(ErrorMessage = "Podaj hasło")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Haslo { get; set; } = "";

    [Display(Name = "Zapamiętaj mnie")]
    public bool ZapamietajMnie { get; set; }
}