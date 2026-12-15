using FarmaciaApp.Models;
using FarmaciaApp.Services;
using Spectre.Console;

namespace FarmaciaApp.Screens;

public class ProductoScreen
{
    private readonly ProductoService _productoService;

    public ProductoScreen(ProductoService productoService)
    {
        _productoService = productoService;
    }

    public async Task MostrarMenuAsync()
    {
        bool volver = false;
        while (!volver)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[bold green]Gestion de Productos (EF Core)[/]").RuleStyle("green"));

            var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[yellow]Seleccione una accion:[/]")
                    .AddChoices(
                        "1. Listar todos los productos",
                        "2. Buscar producto por nombre o categoria",
                        "3. Registrar nuevo producto",
                        "4. Editar producto existente",
                        "5. Eliminar producto",
                        "0. Volver al menu principal"
                    ));

            switch (opcion[0])
            {
                case '1':
                    await ListarAsync();
                    break;
                case '2':
                    await BuscarAsync();
                    break;
                case '3':
                    await RegistrarAsync();
                    break;
                case '4':
                    await EditarAsync();
                    break;
                case '5':
                    await EliminarAsync();
                    break;
                case '0':
                    volver = true;
                    break;
            }
        }
    }

    private async Task ListarAsync()
    {
        var productos = await _productoService.ListarProductosAsync();
        RenderizarTabla(productos);
        Pausar();
    }

    private async Task BuscarAsync()
    {
        var termino = AnsiConsole.Ask<string>("[green]Ingrese nombre o categoria a buscar:[/]");
        var resultados = await _productoService.BuscarProductosAsync(termino);
        RenderizarTabla(resultados);
        Pausar();
    }

    private async Task RegistrarAsync()
    {
        AnsiConsole.MarkupLine("\n[bold green]--- Registrar Nuevo Producto ---[/]");
        var producto = new Producto
        {
            Nombre = AnsiConsole.Ask<string>("Nombre del medicamento/producto:"),
            Categoria = AnsiConsole.Ask<string>("Categoria (ej. Analgesico, Antibiotico):"),
            Precio = AnsiConsole.Ask<decimal>("Precio:"),
            Stock = AnsiConsole.Ask<int>("Stock disponible:"),
            RequiereReceta = AnsiConsole.Confirm("Requiere receta medica?")
        };

        try
        {
            await _productoService.RegistrarProductoAsync(producto);
            AnsiConsole.MarkupLine("[bold green]Producto registrado correctamente.[/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[bold red]Error: {Markup.Escape(ex.Message)}[/]");
        }

        Pausar();
    }

    private async Task EditarAsync()
    {
        var id = AnsiConsole.Ask<int>("[yellow]Ingrese el ID del producto a editar:[/]");
        var producto = await _productoService.ObtenerProductoAsync(id);

        if (producto is null)
        {
            AnsiConsole.MarkupLine("[bold red]No se encontro ningun producto con ese ID.[/]");
            Pausar();
            return;
        }

        producto.Nombre = AnsiConsole.Ask("Nuevo nombre:", producto.Nombre);
        producto.Categoria = AnsiConsole.Ask("Nueva categoria:", producto.Categoria);
        producto.Precio = AnsiConsole.Ask("Nuevo precio:", producto.Precio);
        producto.Stock = AnsiConsole.Ask("Nuevo stock:", producto.Stock);
        producto.RequiereReceta = AnsiConsole.Confirm("Requiere receta medica?", producto.RequiereReceta);

        try
        {
            await _productoService.ActualizarProductoAsync(producto);
            AnsiConsole.MarkupLine("[bold green]Producto actualizado correctamente.[/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[bold red]Error: {Markup.Escape(ex.Message)}[/]");
        }

        Pausar();
    }

    private async Task EliminarAsync()
    {
        var id = AnsiConsole.Ask<int>("[red]Ingrese el ID del producto a eliminar:[/]");
        bool eliminado = await _productoService.EliminarProductoAsync(id);

        if (eliminado)
            AnsiConsole.MarkupLine("[bold green]Producto eliminado correctamente.[/]");
        else
            AnsiConsole.MarkupLine("[bold red]No se encontro el producto especificado.[/]");

        Pausar();
    }

    private static void RenderizarTabla(List<Producto> productos)
    {
        if (productos.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No hay productos registrados para mostrar.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Nombre");
        table.AddColumn("Categoria");
        table.AddColumn("Precio");
        table.AddColumn("Stock");
        table.AddColumn("Receta");

        foreach (var p in productos)
        {
            table.AddRow(
                p.Id.ToString(),
                Markup.Escape(p.Nombre),
                Markup.Escape(p.Categoria),
                $"${p.Precio:F2}",
                p.Stock.ToString(),
                p.RequiereReceta ? "Si" : "No"
            );
        }

        AnsiConsole.Write(table);
    }

    private static void Pausar()
    {
        AnsiConsole.MarkupLine("\n[grey]Presione cualquier tecla para continuar...[/]");
        Console.ReadKey(true);
    }
}
