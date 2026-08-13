using System;
using System.Collections.Generic;
using System.Text;
using VehiculosExpress.Models;
using VehiculosExpress.Services;
using VehiculosExpress.Repository;
using Spectre.Console;

namespace VehiculosExpress.Screens
{
    internal class MenuPrincipal
    {
        private readonly VehiculoService _vehiculoService;

        public MenuPrincipal(VehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

        public void MostrarMenu()
        {

            

            bool salir = false;
            while (!salir)

            {
               
                AnsiConsole.Write(new FigletText("Renta Car").Centered().Color(Color.Blue));

                var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[orange1]Seleccione una opción:[/]")
                    .AddChoices(
                    "Agregar Vehículo",
                    "Ver Vehículos",
                    "Actualizar Vehículo",
                    "Eliminar Vehículo",
                    "Salir"));

              
                switch (opcion)
                {
                    case "Agregar Vehículo":
                        RegistrarVehiculoScreen();
                        break;

                    case "Ver Vehículos":
                        
                        VerVehiculosScreen();
                        break;

                    case "Actualizar Vehículo":
                        ActualizarVehiculoScreen();
                        break;

                    case "Eliminar Vehículo":
                        EliminarVehiculoScreen(); 
                        break;
                    case "Salir":
                        salir = true;
                        break;
                }

                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[grey]Presiona cualquier tecla para continuar...[/]");
                Console.ReadKey();
            }

        }
        private void RegistrarVehiculoScreen()
        {
            VerVehiculosScreen();
            AnsiConsole.MarkupLine("[bold yellow]Registrar Vehículo[/]");
            AnsiConsole.MarkupLine("[green]Ingrese los datos del vehículo:[/]\n");
            var marca = AnsiConsole.Ask<string>("[green]Marca:[/]");
            var modelo = AnsiConsole.Ask<string>("[green]Modelo:[/]");
            var color = AnsiConsole.Ask<string>("[green]Color:[/]");
            var anio = AnsiConsole.Ask<int>("[green]Año:[/]");

            AnsiConsole.MarkupLine("[yellow]Agregando vehículo...[/]");

            AnsiConsole.Status()
               .Start("...", ctx =>
               {
                   Thread.Sleep(3000);
               });

            var vehiculo = new Vehiculos
            {
                Marca = marca,
                Modelo = modelo,
                Color = color,
                Anio = anio
            };
            _vehiculoService.AgregarVehiculo(vehiculo);
            AnsiConsole.MarkupLine("[green]Vehículo agregado exitosamente.[/]");
            
        }

        public void VerVehiculosScreen()
        {
            AnsiConsole.Clear(); 

            var tabla = new Table()
                       .BorderStyle(new Style(Color.Orange1))
                       .Border(TableBorder.Rounded)
                       .AddColumn("[yellow]ID[/]")
                       .AddColumn("[yellow]Marca[/]")
                       .AddColumn("[yellow]Modelo[/]")
                       .AddColumn("[yellow]Color[/]")
                       .AddColumn("[yellow]Año[/]");

            foreach (var v in _vehiculoService.ObtenerVehiculos())
            {
                tabla.AddRow(
                    v.Id.ToString(),
                    v.Marca,
                    v.Modelo,
                    v.Color,
                    v.Anio.ToString()
                );
            }
            AnsiConsole.Write(tabla);

        }
        public void ActualizarVehiculoScreen()
        {
            AnsiConsole.Clear();
            VerVehiculosScreen();

            int id = AnsiConsole.Ask<int>("Ingrese el [yellow]ID del vehículo a actualizar:[/]");
            var existing = _vehiculoService.ObtenerVehiculos().Find(v => v.Id == id);
            if (existing == null)
            {
                AnsiConsole.MarkupLine("[red]No se encontró ninguna credencial con ese ID.[/]");
                return;
            }
            var Marca = AnsiConsole.Ask<string>($"[yellow]Marca actual: [/][green]{existing.Marca}[/]\nIngrese la nueva marca:[/]");
            var Modelo = AnsiConsole.Ask<string>($"[yellow]Modelo actual: [/][green]{existing.Modelo}[/]\nIngrese el nuevo modelo:[/]");
            var Color = AnsiConsole.Ask<string>($"[yellow]Color actual: [/][green]{existing.Color}[/]\nIngrese el nuevo color:[/]");
            var Anio = AnsiConsole.Ask<int>($"[yellow]Año actual: [/][green]{existing.Anio}[/]\nIngrese el nuevo año:[/]");
            
            AnsiConsole.MarkupLine("[green]Actualizando vehiculo...[/]");

            AnsiConsole.Status()
               .Start("...", ctx =>
               {
                   Thread.Sleep(3000);
               });

            _vehiculoService.ActualizarVehiculo(id, Marca, Modelo, Color, Anio);
            AnsiConsole.MarkupLine("[green]Vehiculo actualizado exitosamente.[/]");
        }


        public void EliminarVehiculoScreen()
        {
            AnsiConsole.Clear();
            VerVehiculosScreen();

            int id = AnsiConsole.Ask<int>("Ingrese el [yellow]ID del vehículo a eliminar:[/]");
            if (AnsiConsole.Confirm($"[yellow]¿Está seguro de que desea eliminar el vehículo con ID [/][red]{id}?[/]\n"))
            {
                AnsiConsole.MarkupLine("[red]Eliminando vehiculo...[/]");
                AnsiConsole.Status()
               .Start("...", ctx =>
               {
                   Thread.Sleep(3000);
               });

                _vehiculoService.EliminarVehiculo(id);
                AnsiConsole.MarkupLine("[red]Vehiculo eliminado exitosamente.[/]");
            }else{
                AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
                return;
            }
            

            
        }



    }
          

}
