using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models
{
    public class ZgloszenieModel
    {
        public int Id { get; set; }

        // Zgłoszona odpowiedź
        public int OdpowiedzId { get; set; }
        public virtual OdpowiedzModel? Odpowiedz { get; set; }

        // Użytkownik zgłaszający
        [Required]
        public string ZglaszajacyId { get; set; } = "";

        public virtual UzytkownikAplikacjiModel? Zglaszajacy { get; set; }

        [Required]
        [StringLength(300)]
        public string Powod { get; set; } = "";

        [StringLength(30)]
        public string Status { get; set; } = "Oczekujące";

        public DateTime DataZgloszenia { get; set; } = DateTime.Now;
    }
}