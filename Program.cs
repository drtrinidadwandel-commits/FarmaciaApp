using FarmaciaApp.Database;
using FarmaciaApp.Repository;
using FarmaciaApp.Screens;
using FarmaciaApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddDbContext<FarmaciaDbContext>(options =>
    options.UseSqlite("Data Source=farmacia.db"));

services.AddScoped<ClienteRepository>();
services.AddScoped<ProductoRepository>();
services.AddScoped<ClienteService>();
services.AddScoped<ProductoService>();
services.AddScoped<ClienteScreen>();
services.AddScoped<ProductoScreen>();
services.AddScoped<MainScreen>();

using var serviceProvider = services.BuildServiceProvider();

using (var scope = serviceProvider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FarmaciaDbContext>();
    await db.Database.EnsureCreatedAsync();
}

var mainScreen = serviceProvider.GetRequiredService<MainScreen>();
await mainScreen.IniciarAsync();
