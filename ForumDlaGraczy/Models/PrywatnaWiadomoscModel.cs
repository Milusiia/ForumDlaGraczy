using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models;

public class PrywatnaWiadomoscModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, ErrorMessage = "Temat może mieć maksymalnie 100 znaków")]
    public string Temat { get; set; } = "";

    [Required]
    [StringLength(1000, ErrorMessage = "Tresc może mieć maksymalnie 1000 znaków")]
    public string Tresc { get; set; } = "";

    public DateTime DataWyslania { get; set; } = DateTime.Now;
    public bool CzyPrzeczytana { get; set; } = false;
    public bool UsunietaPrzezNadawce { get; set; } = false;
    public bool UsunietaPrzezOdbiorce { get; set; } = false;

    // Relacja do nadawcy
    public string NadawcaId { get; set; } = "";
    public virtual UzytkownikAplikacjiModel? Nadawca { get; set; }

    public string OdbiorcaId { get; set; } = "";
    public virtual UzytkownikAplikacjiModel? Odbiorca { get; set; }
}