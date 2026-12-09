using System.Net;

namespace ForumDlaGraczy.Helpers;

public static class EmotikonyHelper
{
    public static readonly Dictionary<string, string> Zestaw = new()
    {
        [":)"] = "😊",
        [":D"] = "😄",
        [":("] = "😢",
        [";)"] = "😉",
        [":P"] = "😛",
        ["<3"] = "❤️",
        ["(gg)"] = "🏆",
        ["(gra)"] = "🎮",
        ["(ogien)"] = "🔥"
    };

    public static string Zamien(string tresc)
    {
        if (string.IsNullOrEmpty(tresc))
        {
            return "";
        }

        // Najpierw kodujemy HTML dla bezpieczeństwa, potem zamieniamy kody na emotikony
        var wynik = WebUtility.HtmlEncode(tresc);
        foreach (var (kod, emoji) in Zestaw)
        {
            wynik = wynik.Replace(WebUtility.HtmlEncode(kod), emoji);
        }

        return wynik;
    }
}
