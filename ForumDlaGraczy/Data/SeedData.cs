using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ForumDlaGraczy.Data;

public static class SeedData
{
    public static async Task InicjalizujAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<UzytkownikAplikacjiModel>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        // Role (dla panelu administracyjnego Osoby B)
        foreach (var rola in new[] { "Administrator", "Moderator" })
        {
            if (!await roleManager.RoleExistsAsync(rola))
            {
                await roleManager.CreateAsync(new IdentityRole(rola));
            }
        }

        // Przykładowi użytkownicy 
        var gracz = await userManager.FindByNameAsync("Gracz1");
        if (gracz == null)
        {
            gracz = new UzytkownikAplikacjiModel
            {
                UserName = "Gracz1",
                Email = "gracz1@forum.pl",
                DataRejestracji = DateTime.Now.AddDays(-10)
            };
            await userManager.CreateAsync(gracz, "Gracz123!");
        }

        var gracz2 = await userManager.FindByNameAsync("Gracz2");
        if (gracz2 == null)
        {
            gracz2 = new UzytkownikAplikacjiModel
            {
                UserName = "Gracz2",
                Email = "gracz2@forum.pl",
                DataRejestracji = DateTime.Now.AddDays(-5)
            };
            await userManager.CreateAsync(gracz2, "Gracz123!");
        }

        var moderator = await userManager.FindByNameAsync("Moderator");
        if (moderator == null)
        {
            moderator = new UzytkownikAplikacjiModel
            {
                UserName = "Moderator",
                Email = "moderator@forum.pl",
                DataRejestracji = DateTime.Now.AddDays(-20)
            };
            await userManager.CreateAsync(moderator, "Moderator123!");
        }
        if (!await userManager.IsInRoleAsync(moderator, "Moderator"))
        {
            await userManager.AddToRoleAsync(moderator, "Moderator");
        }

        var admin = await userManager.FindByNameAsync("Admin");
        if (admin == null)
        {
            admin = new UzytkownikAplikacjiModel
            {
                UserName = "Admin",
                Email = "admin@forum.pl",
                DataRejestracji = DateTime.Now.AddDays(-30)
            };
            await userManager.CreateAsync(admin, "Admin123!");
        }
        if (!await userManager.IsInRoleAsync(admin, "Administrator"))
        {
            await userManager.AddToRoleAsync(admin, "Administrator");
        }

        // Kategorie i podfora
        if (!await context.Kategorie.AnyAsync())
        {
            var katGry = new KategoriaForumModel { Nazwa = "Gry komputerowe", Opis = "Dyskusje o grach PC" };
            var katMulti = new KategoriaForumModel { Nazwa = "Gry multiplayer", Opis = "Rozgrywki sieciowe" };
            var katSprzet = new KategoriaForumModel { Nazwa = "Sprzęt gamingowy", Opis = "Karty, procesory, peryferia" };

            context.Kategorie.AddRange(katGry, katMulti, katSprzet);
            await context.SaveChangesAsync();

            var podfora = new List<PodforumModel>
            {
                new() { Nazwa = "Gry RPG", Opis = "Wiedźmin, Baldur's Gate, Cyberpunk", KategoriaForumId = katGry.Id },
                new() { Nazwa = "Minecraft", Opis = "Serwery, mody i budowle", KategoriaForumId = katMulti.Id },
                new() { Nazwa = "Counter-Strike", Opis = "Taktyki i turnieje CS2", KategoriaForumId = katMulti.Id },
                new() { Nazwa = "Karty graficzne", Opis = "Pomoc w wyborze GPU", KategoriaForumId = katSprzet.Id }
            };

            context.Podfora.AddRange(podfora);
            await context.SaveChangesAsync();
        }

        // Uzupełnienie wszystkich podforów z PDF-a i gier
        var domyslnaKatId = (await context.Kategorie.FirstOrDefaultAsync())?.Id;
        var katMultiId = (await context.Kategorie.FirstOrDefaultAsync(k => k.Nazwa == "Gry multiplayer"))?.Id ?? domyslnaKatId;
        var katGryId = (await context.Kategorie.FirstOrDefaultAsync(k => k.Nazwa == "Gry komputerowe"))?.Id ?? domyslnaKatId;
        var katSprzetId = (await context.Kategorie.FirstOrDefaultAsync(k => k.Nazwa == "Sprzęt gamingowy"))?.Id ?? domyslnaKatId;

        var gryDoDodania = new List<PodforumModel>
        {
            new() { Nazwa = "Gry akcji", Opis = "Dynamiczne gry singleplayer i fabularne", KategoriaForumId = katGryId },
            new() { Nazwa = "Gry strategiczne", Opis = "RTS, strategie turowe i symulatory", KategoriaForumId = katGryId },
            new() { Nazwa = "League of Legends", Opis = "Summoner's Rift, buildy i dywizje", KategoriaForumId = katMultiId ?? katGryId },
            new() { Nazwa = "Valorant", Opis = "Agenci, taktyki i rangi", KategoriaForumId = katMultiId ?? katGryId },
            new() { Nazwa = "Fortnite", Opis = "Battle Royale i tryb kreatywny", KategoriaForumId = katMultiId ?? katGryId },
            new() { Nazwa = "Wiedźmin 3", Opis = "Questy, mody i buildy Geralta", KategoriaForumId = katGryId ?? katMultiId },
            new() { Nazwa = "GTA V", Opis = "Fabuła, GTA Online i RP", KategoriaForumId = katGryId ?? katMultiId },
            new() { Nazwa = "GTA VI", Opis = "Fabuła i dyskusje", KategoriaForumId = katGryId ?? katMultiId },
            new() { Nazwa = "The Sims 4", Opis = "Dodatki, mody i budowanie", KategoriaForumId = katGryId ?? katMultiId },
            new() { Nazwa = "Guild Wars 2", Opis = "MMORPG, WvW, raidy i buildy", KategoriaForumId = katMultiId ?? katGryId },
            new() { Nazwa = "Slay the Spire", Opis = "Karcianka roguelike, talie i Ascension", KategoriaForumId = katGryId ?? katMultiId },
            new() { Nazwa = "DayZ", Opis = "Survival, serwery i przetrwanie", KategoriaForumId = katMultiId ?? katGryId },
            new() { Nazwa = "No Man's Sky", Opis = "Eksploracja kosmosu, bazy i ekspedycje", KategoriaForumId = katGryId ?? katMultiId },
            new() { Nazwa = "Procesory", Opis = "CPU do gier i chłodzenie", KategoriaForumId = katSprzetId },
            new() { Nazwa = "Klawiatury i myszy", Opis = "Peryferia dla graczy", KategoriaForumId = katSprzetId }
        };

        foreach (var gra in gryDoDodania)
        {
            if (gra.KategoriaForumId != null && !await context.Podfora.AnyAsync(p => p.Nazwa == gra.Nazwa))
            {
                context.Podfora.Add(gra);
            }
        }
        await context.SaveChangesAsync();

        // Przypisanie obrazków gier w bazie
        var obrazkiGier = new Dictionary<string, string>
        {
            ["Minecraft"] = "minecraft.jpg",
            ["Counter-Strike"] = "counter-strike-2.avif",
            ["League of Legends"] = "lol.jpg",
            ["Valorant"] = "valorant.jpg",
            ["Fortnite"] = "fortnite.jpg",
            ["Wiedźmin 3"] = "wiedźmin3.jpg",
            ["GTA V"] = "gta5.jpg",
            ["GTA VI"] = "gta6.webp",
            ["Guild Wars 2"] = "gw2.jpg",
            ["Slay the Spire"] = "slay_the_spire.jpg",
            ["The Sims 4"] = "sims4.jpg",
            ["DayZ"] = "dayz.jpg",
            ["No Man's Sky"] = "nomansky.avif"
        };

        var wszystkiePodfora = await context.Podfora.ToListAsync();
        foreach (var podforum in wszystkiePodfora)
        {
            if (obrazkiGier.TryGetValue(podforum.Nazwa, out var plik) && podforum.ObrazekUrl != plik)
            {
                podforum.ObrazekUrl = plik;
            }
        }
        await context.SaveChangesAsync();

        // Przykładowe ogłoszenia
        if (!await context.Ogloszenia.AnyAsync())
        {
            context.Ogloszenia.AddRange(
                new OgloszenieModel
                {
                    Tytul = "Witamy na PlayerZone!",
                    Tresc = "Zachęcamy do zakładania kont, tworzenia wątków i dzielenia się zrzutami ekranu z gier."
                },
                new OgloszenieModel
                {
                    Tytul = "Prace techniczne na serwerze",
                    Tresc = "Planowane prace techniczne w ten weekend w godzinach nocnych."
                }
            );
            await context.SaveChangesAsync();
        }

        // Przykładowe wątki i odpowiedzi
        if (!await context.Topics.AnyAsync())
        {
            var minecraft = await context.Podfora.FirstOrDefaultAsync(p => p.Nazwa == "Minecraft");
            var rpg = await context.Podfora.FirstOrDefaultAsync(p => p.Nazwa == "Gry RPG");

            if (minecraft != null && rpg != null)
            {
                var watek1 = new WatekModel
                {
                    Tytul = "Jaki serwer Minecraft polecacie na start?",
                    PodforumId = minecraft.Id,
                    UzytkownikAplikacjiId = gracz.Id,
                    CzyPrzypiety = true,
                    LiczbaOdslon = 15,
                    DataUtworzenia = DateTime.Now.AddDays(-2)
                };

                var watek2 = new WatekModel
                {
                    Tytul = "Najlepsze gry RPG na długie wieczory",
                    PodforumId = rpg.Id,
                    UzytkownikAplikacjiId = admin.Id,
                    LiczbaOdslon = 8,
                    DataUtworzenia = DateTime.Now.AddDays(-1)
                };

                context.Topics.AddRange(watek1, watek2);
                await context.SaveChangesAsync();

                context.Posts.AddRange(
                    new OdpowiedzModel
                    {
                        WatekId = watek1.Id,
                        UzytkownikAplikacjiId = gracz.Id,
                        Tresc = "Szukam spokojnego serwera survival bez griefingu.",
                        DataUtworzenia = DateTime.Now.AddDays(-2)
                    },
                    new OdpowiedzModel
                    {
                        WatekId = watek1.Id,
                        UzytkownikAplikacjiId = admin.Id,
                        Tresc = "Sprawdź dział z ogłoszeniami, niedawno wrzuciliśmy listę polecanych serwerów!",
                        DataUtworzenia = DateTime.Now.AddDays(-1)
                    },
                    new OdpowiedzModel
                    {
                        WatekId = watek2.Id,
                        UzytkownikAplikacjiId = admin.Id,
                        Tresc = "Zdecydowanie Wiedźmin 3 oraz Baldur's Gate 3. A Wy co polecacie?",
                        DataUtworzenia = DateTime.Now.AddDays(-1)
                    }
                );
                await context.SaveChangesAsync();
            }
        }
        // Przykładowe wątki dla gier
        var przykladoweWatki = new Dictionary<string, (string Tytul, string Tresc)>
        {
            ["Counter-Strike"] = ("Spadki FPS w CS2 po aktualizacji", "Czy ktoś też ma dropy FPS na Mirage po ostatnim patchu?"),
            ["League of Legends"] = ("Kogo banujecie na midzie w tym patchu?", "Szukam propozycji na stabilny climb w Goldzie."),
            ["Valorant"] = ("Najlepszy kontroler na mapie Ascent", "Omen czy Clove — kim gra Wam się lepiej na rankedach?"),
            ["Fortnite"] = ("Szukam ekipy do Zero Build", "Gram głównie wieczorami, ranga Platyna."),
            ["Wiedźmin 3"] = ("Najlepszy build pod znaki na Najwyższej Trudności", "Czy zestaw Gryfa nadal jest najmocniejszy po aktualizacji next-gen?"),
            ["GTA V"] = ("Polecane serwery GTA RP w Polsce", "Gdzie warto zacząć, żeby był fajny klimat i ogarnięta administracja?"),
            ["GTA VI"] = ("Czego najbardziej oczekujecie w GTA VI?", "Vice City wygląda obłędnie na zwiastunie — jakie macie teorie?"),
            ["The Sims 4"] = ("Ulubione dodatki do The Sims 4", "Który dodatek według Was wprowadza najwięcej fajnej rozgrywki?"),
            ["Guild Wars 2"] = ("Jaka profesja na start w GW2?", "Czy Guardian albo Necromancer to dobry wybór dla początkującego?"),
            ["Slay the Spire"] = ("Najlepsze synergie kart dla Ironclada", "Jakie talie najlepiej działają Wam na wyższych poziomach Ascension?"),
            ["DayZ"] = ("Gdzie szukać najlepszego lootu w Chernarus?", "Wolicie bazy w głębi mapy czy szybkie wypady na NWAF?"),
            ["No Man's Sky"] = ("Najładniejsze planety do budowy bazy", "Podzielcie się koordynatami ciekawych układów!")
        };

        foreach (var (nazwaPodforum, (tytul, tresc)) in przykladoweWatki)
        {
            var podforum = await context.Podfora.FirstOrDefaultAsync(p => p.Nazwa == nazwaPodforum);
            if (podforum != null && !await context.Topics.AnyAsync(t => t.PodforumId == podforum.Id))
            {
                var nowyWatek = new WatekModel
                {
                    Tytul = tytul,
                    PodforumId = podforum.Id,
                    UzytkownikAplikacjiId = gracz.Id,
                    LiczbaOdslon = 5,
                    DataUtworzenia = DateTime.Now.AddHours(-3)
                };
                context.Topics.Add(nowyWatek);
                await context.SaveChangesAsync();

                context.Posts.Add(new OdpowiedzModel
                {
                    WatekId = nowyWatek.Id,
                    UzytkownikAplikacjiId = gracz.Id,
                    Tresc = tresc,
                    DataUtworzenia = DateTime.Now.AddHours(-3)
                });
                await context.SaveChangesAsync();
            }
        }

        // Przykładowe prywatne wiadomości
        if (!await context.PrywatneWiadomosci.AnyAsync())
        {
            context.PrywatneWiadomosci.AddRange(
                new PrywatnaWiadomoscModel
                {
                    NadawcaId = gracz.Id,
                    OdbiorcaId = gracz2.Id,
                    Temat = "Wspólna gra w Minecrafta?",
                    Tresc = "Hej, wbijasz dzisiaj wieczorem na serwer survival?",
                    DataWyslania = DateTime.Now.AddHours(-2)
                },
                new PrywatnaWiadomoscModel
                {
                    NadawcaId = admin.Id,
                    OdbiorcaId = gracz.Id,
                    Temat = "Witamy na forum!",
                    Tresc = "Cześć Gracz1, w razie pytań pisz śmiało do administracji.",
                    CzyPrzeczytana = true,
                    DataWyslania = DateTime.Now.AddDays(-1)
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
