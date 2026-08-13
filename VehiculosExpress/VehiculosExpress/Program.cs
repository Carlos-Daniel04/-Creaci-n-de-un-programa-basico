using VehiculosExpress.Screens;
using VehiculosExpress.Services;
using VehiculosExpress.Repository;
using VehiculosExpress.Database;

class Program
{
    static void Main(string[] args)
    {
        string dbPath = Path.Combine(AppContext.BaseDirectory, "vehiculos.db");
        Console.WriteLine($"Base de datos en: {dbPath}");

        using var context = new AppDbContext(dbPath);

        // Crea la base de datos y la tabla si no existe
        context.Database.EnsureCreated();

        var vehiculosRepository = new VehiculosRepository(context);
        var servicios = new VehiculoService(vehiculosRepository);
        var menu = new MenuPrincipal(servicios);

        menu.MostrarMenu();

    }
}