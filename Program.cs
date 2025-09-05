using POSCelulares.Data;
using POSCelulares.Data.Contexts;
using POSCelulares.Entities;
using POSCelulares.Services;
using POSCelulares.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddServices()
                .AddPersistenceLayer(builder.Configuration)
                .AddServicesLayer();

var app = builder.Build();

#region SeedData
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PosDbContext>();

    if (!context.Categorias.Any())
    {
        context.Categorias.AddRange(
            new Categoria { Nombre = "Celulares" },
            new Categoria { Nombre = "Auriculares" }
        );
    }

    if (!context.Productos.Any())
    {
        context.Productos.AddRange(
            new Producto { Marca = "Apple", Modelo = "iPhone 12", SKU = "CAT-001-0001", Estado = Estado.Disponible, IMEI = "490154203237518", Precio = 25000, CategoriaId = 1 },
            new Producto { Marca = "Samsung", Modelo = "Galaxy S21", SKU = "CAT-001-0002", Estado = Estado.Disponible, IMEI = "490154203237519", Precio = 22000, CategoriaId = 1 }
        );
    }

    context.SaveChanges();
}
#endregion

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
