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
        }
    }
}