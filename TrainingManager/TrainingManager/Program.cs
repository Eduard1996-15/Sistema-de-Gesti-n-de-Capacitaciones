using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Models;
using TrainingManager.Domain.Interfaces;
using TrainingManager.Infrastructure.Repositories;
using TrainingManager.Application.Interfaces;
using TrainingManager.Application.Services;
using TrainingManager.Extensions;

//crear aplicación
var builder = WebApplication.CreateBuilder(args);

// Configurar base de datos PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                      Environment.GetEnvironmentVariable("DATABASE_URL");

// comportamiento global de fechas para Npgsql
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.SetPostgresVersion(new Version(12, 0));
    })
);

// Configurar Identity
builder.Services.AddIdentity<UsuarioSistema, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Registrar repositorios - Infrastructure Layer
builder.Services.AddScoped<ICapacitacionRepository, CapacitacionRepository>();
builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddScoped<ICapacitadorRepository, CapacitadorRepository>();
builder.Services.AddScoped<ISolicitudRepository, SolicitudRepository>();
builder.Services.AddScoped<ITipoCapacitacionRepository, TipoCapacitacionRepository>();
builder.Services.AddScoped<IModalidadRepository, ModalidadRepository>();
builder.Services.AddScoped<IRolRepository, RolRepository>();

// Registrar servicios - Application Layer
builder.Services.AddScoped<ICapacitacionService, CapacitacionService>();
builder.Services.AddScoped<IFuncionarioService, FuncionarioService>();

// Agregar servicios de Razor Pages
builder.Services.AddRazorPages();

// Configurar rutas de controladores si necesitas algunos controladores MVC
builder.Services.AddControllersWithViews();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;
});

var app = builder.Build();

// Asegurar que la base de datos tenga todos los campos necesarios
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        await context.Database.EnsureCreatedAsync();
        await context.EnsureDatabaseFieldsExistAsync();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error al asegurar que los campos de la base de datos existan");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Mapear las piginas de Razor
app.MapRazorPages();

// Configurar ruta predeterminada para el controlador Home
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// Redirigir a Home/Index cuando se accede
/*app.MapGet("/", context => {
    context.Response.Redirect("/Account/Login");
    return Task.CompletedTask;
});*/

app.Run();