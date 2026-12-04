using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models.ViewModels;

public class RejestracjaViewModel
{
    [Required(ErrorMessage = "Podaj nazwę Użytkownika")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Nazwa użytkownika musi mieć minimum 3 do maksymalnie 30 znaków.")]
    [Display(Name = "Nazwa Użytkownika")]
    public string NazwaUzytkownika {get;set;} ="";   

    [Required(ErrorMessage = "Podaj adres email")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Adres email musi mieć minimum 6 znaków")]
    [EmailAddress]
    [Display(Name = "Adres email")]
    public string Email {get;set;} ="";

    [Required(ErrorMessage = "Podaj hasło")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "Hasło musi mieć minimum 6 znaków")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Haslo {get;set;} ="";

    [Required(ErrorMessage = "Powtórz hasło")]
    [DataType(DataType.Password)]
    [Display(Name = "Powtórz hasło")]
    [Compare("Haslo", ErrorMessage = "Hasła muszą być takie same")]
    public string PowtorzHaslo {get;set;} ="";
}