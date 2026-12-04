using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForumDlaGraczy.Models;

public class OdpowiedzModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Treść nie może być pusta")]
    public string Tresc { get; set; } = "";

    public DateTime DataUtworzenia { get; set; } = DateTime.Now;

    // Kto napisał
    public string UzytkownikAplikacjiId { get; set; } = "";
    public virtual UzytkownikAplikacjiModel? Autor { get; set; }

    // W jakim wątku
    public int WatekId { get; set; }
    [ForeignKey("WatekId")]
    public virtual WatekModel? Temat { get; set; }

    public virtual ICollection<ZalacznikModel> Zalaczniki { get; set; } = new List<ZalacznikModel>();
}
