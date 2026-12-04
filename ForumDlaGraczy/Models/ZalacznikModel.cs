using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models;

public class ZalacznikModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    public string NazwaPliku { get; set; } = ""; // oryginalna nazwa, np. "screen.png"

    [Required]
    public string SciezkaPliku { get; set; } = ""; // ścieżka na serwerze

    public long RozmiarBajty { get; set; }

    public int OdpowiedzId { get; set; }
    public virtual OdpowiedzModel? Odpowiedz { get; set; }
}