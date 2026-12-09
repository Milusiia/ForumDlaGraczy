using System.ComponentModel.DataAnnotations;

namespace ForumDlaGraczy.Models
{
    public class ModeratorPodforumModel
    {
        public int Id { get; set; }

        [Required]
        public string UzytkownikId { get; set; } = "";

        public virtual UzytkownikAplikacjiModel? Uzytkownik { get; set; }

        public int PodforumId { get; set; }

        public virtual PodforumModel? Podforum { get; set; }
    }
}