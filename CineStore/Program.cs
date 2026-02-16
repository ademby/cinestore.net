using CineStore.Data;
using CineStore.Repositories;
using CineStore.Interceptors;
using CineStore.Models;
using CineStore.Services.ServiceContracts;
using CineStore.Services.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages();

/*
  AuditInterceptor, voici l'explication demandée dans le TP:
  l'ajout d'un intercepteur de type "SaveChangesInterceptor",
  permet l'invocation de la methode "SavingChanges" juste avant
  l'envoi des requetes vers la BD. Ce qui nous permet de "intercepter"
  toutes requetes et d'en savoir le contenu.
*/
builder.Services.AddSingleton<AuditInterceptor>();
// Maintenant les services.
builder.Services.AddScoped<IGenreService,GenreService>();
builder.Services.AddScoped<IMovieService,MovieService>();
builder.Services.AddScoped<ICustomerService,CustomerService>();
builder.Services.AddScoped<IImageUploaderService,ImageUploaderService>();
// Et les repositories.
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ICustomerMembershipRepository,CustomerMembershipRepository>();
builder.Services.AddScoped<IMovieGenreRepository,MovieGenreRepository>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    "default",
    "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();
