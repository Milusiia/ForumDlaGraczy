using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models.ViewModels;

public class NowyWatekViewModel
{
    public int PodforumId { get; set; }

    [Required(ErrorMessage = "Podaj tytuł wątku.")]
    [StringLength(100, ErrorMessage = "Tytuł może mieć maksymalnie 100 znaków.")]
    [Display(Name = "Tytuł wątku")]
    public string Tytul { get; set; } = "";

    [Required(ErrorMessage = "Podaj treść wiadomości.")]
    [Display(Name = "Treść wiadomości")]
    public string Tresc { get; set; } = "";
}
