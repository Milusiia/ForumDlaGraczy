using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models.ViewModels;

public class EdycjaProfiluViewModel
{
    [Required(ErrorMessage = "Adres email jest wymagany.")]
    [EmailAddress(ErrorMessage = "Nieprawidłowy format adresu email.")]
    [Display(Name = "Adres email")]
    public string Email { get; set;} = "";   
    
    // ilość wyświetlanych wątków na stronie - domyślnie 10 jeśli użytkownik zwiększy tą wartość np na 20 to bedzie sie wyświetlać 20
    [Required(ErrorMessage = "Podaj liczbę wiadomości na stronę")]    
    [Range(5, 50, ErrorMessage = "Wybierz wartość od 5 do 50.")]    
    [Display(Name = "Wiadomości na stronę")]
    public int WiadomosciNaStrone { get; set; }

    [Required(ErrorMessage = "Wybierz skórkę interfejsu.")]
    [Display(Name = "Skórka interfejsu")]
    public string WybranaSkorka { get; set; } = "Ciemna";
}