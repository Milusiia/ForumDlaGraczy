using Microsoft.EntityFrameworkCore;
using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Pobranie adresu bazy z appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Rejestracja bazy danych
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<UzytkownikAplikacjiModel, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Konto/Logowanie";
    options.AccessDeniedPath = "/Konto/BrakDostepu";
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Inicjalizacja bazy danymi demonstracyjnymi (migracje, role, konta, podfora, wątki)
using (var scope = app.Services.CreateScope())
{
    await SeedData.InicjalizujAsync(scope.ServiceProvider);
}

// Utworzenie roli i wspólnego konta administratora z konfiguracji (jeśli podano)
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UzytkownikAplikacjiModel>>();

    string nazwaRoli = "Administrator";

    if (!await roleManager.RoleExistsAsync(nazwaRoli))
    {
        await roleManager.CreateAsync(new IdentityRole(nazwaRoli));
    }

    string? login = app.Configuration["AdminAccount:Username"];
    string? email = app.Configuration["AdminAccount:Email"];
    string? haslo = app.Configuration["AdminAccount:Password"];

    if (!string.IsNullOrWhiteSpace(login) &&
        !string.IsNullOrWhiteSpace(email) &&
        !string.IsNullOrWhiteSpace(haslo))
    {
        var administrator = await userManager.FindByNameAsync(login);

        if (administrator == null)
        {
            administrator = new UzytkownikAplikacjiModel
            {
                UserName = login,
                Email = email,
                EmailConfirmed = true
            };

            var wynik = await userManager.CreateAsync(administrator, haslo);

            if (!wynik.Succeeded)
            {
                throw new Exception("Nie udało się utworzyć administratora: " +
                    string.Join(", ", wynik.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(administrator, nazwaRoli))
        {
            await userManager.AddToRoleAsync(administrator, nazwaRoli);
        }
    }
}

// Konfiguracja aplikacji
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();