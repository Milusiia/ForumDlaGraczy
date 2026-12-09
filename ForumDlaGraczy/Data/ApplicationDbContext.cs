using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ForumDlaGraczy.Models;

namespace ForumDlaGraczy.Data
{
    public class ApplicationDbContext : IdentityDbContext<UzytkownikAplikacjiModel>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<WatekModel> Topics { get; set; }
        public DbSet<OdpowiedzModel> Posts { get; set; }
        public DbSet<KategoriaForumModel> Kategorie { get; set; }
        public DbSet<PodforumModel> Podfora { get; set; }
        public DbSet<OgloszenieModel> Ogloszenia { get; set; }
        public DbSet<PrywatnaWiadomoscModel> PrywatneWiadomosci { get; set; }
        public DbSet<ZalacznikModel> Zalaczniki { get; set; }
        public DbSet<ModeratorPodforumModel> ModeratorzyPodforow { get; set; }
        public DbSet<ZgloszenieModel> Zgloszenia { get; set; }
        public DbSet<RangaModel> Rangi { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<OdpowiedzModel>()
                .HasOne(p => p.Autor)
                .WithMany(u => u.Posty)
                .HasForeignKey(p => p.UzytkownikAplikacjiId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.Entity<WatekModel>()
                .HasOne(t => t.Autor)
                .WithMany(u => u.Watki)
                .HasForeignKey(t => t.UzytkownikAplikacjiId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PrywatnaWiadomoscModel>()
                .HasOne(w => w.Nadawca)
                .WithMany()
                .HasForeignKey(w => w.NadawcaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PrywatnaWiadomoscModel>()
                .HasOne(w => w.Odbiorca)
                .WithMany()
                .HasForeignKey(w => w.OdbiorcaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacja moderatora z użytkownikiem
            builder.Entity<ModeratorPodforumModel>()
                .HasOne(m => m.Uzytkownik)
                .WithMany()
                .HasForeignKey(m => m.UzytkownikId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacja moderatora z podforum
            builder.Entity<ModeratorPodforumModel>()
                .HasOne(m => m.Podforum)
                .WithMany()
                .HasForeignKey(m => m.PodforumId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacja zgłoszenia z odpowiedzią
            builder.Entity<ZgloszenieModel>()
                .HasOne(z => z.Odpowiedz)
                .WithMany()
                .HasForeignKey(z => z.OdpowiedzId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacja zgłoszenia z użytkownikiem
            builder.Entity<ZgloszenieModel>()
                .HasOne(z => z.Zglaszajacy)
                .WithMany()
                .HasForeignKey(z => z.ZglaszajacyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}