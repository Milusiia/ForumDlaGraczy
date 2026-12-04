using Microsoft.AspNetCore.Identity;

namespace ForumDlaGraczy.Models;

public class UzytkownikAplikacjiModel : IdentityUser
{
    public string? AvatarUrl { get; set; }
    public DateTime DataRejestracji { get; set; } = DateTime.Now;
    public string WybranaSkorka { get; set; } = "Ciemna";
    public int WiadomosciNaStrone { get; set; } = 10;

    public virtual ICollection<WatekModel> Watki { get; set; } = new List<WatekModel>();
    public virtual ICollection<OdpowiedzModel> Posty { get; set; } = new List<OdpowiedzModel>();
}
