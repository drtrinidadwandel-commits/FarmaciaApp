using FarmaciaApp.Models;
using FarmaciaApp.Services;
using Spectre.Console;

namespace FarmaciaApp.Screens;

public class ClienteScreen
{
    private readonly ClienteService _clienteService;

    public ClienteScreen(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    public async Task MostrarMenuAsync()
    {
        bool volver = false;
        while (!volver)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[bold cyan]Gestion de Clientes (EF Core)[/]").RuleStyle("cyan"));

            var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[yellow]Seleccione una accion:[/]")
                    .AddChoices(
                        "1. Listar todos los clientes",
                        "2. Buscar cliente por nombre o cedula",
                        "3. Registrar nuevo cliente",
                        "4. Editar cliente existente",
                        "5. Eliminar cliente",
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
        var clientes = await _clienteService.ListarClientesAsync();
        RenderizarTabla(clientes);
        Pausar();
    }

    private async Task BuscarAsync()
    {
        var termino = AnsiConsole.Ask<string>("[green]Ingrese nombre o cedula a buscar:[/]");
        var resultados = await _clienteService.BuscarClientesAsync(termino);
        RenderizarTabla(resultados);
        Pausar();
    }

    private async Task RegistrarAsync()
    {
        AnsiConsole.MarkupLine("\n[bold green]--- Registrar Nuevo Cliente ---[/]");
        var cliente = new Cliente
        {
            Nombre = AnsiConsole.Ask<string>("Nombre completo:"),
            Cedula = AnsiConsole.Ask<string>("Cedula:"),
            Telefono = AnsiConsole.Ask<string>("Telefono:"),
            Email = AnsiConsole.Ask<string>("Correo electronico:")
        };

        try
        {
            await _clienteService.RegistrarClienteAsync(cliente);
            AnsiConsole.MarkupLine("[bold green]Cliente registrado correctamente.[/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[bold red]Error: {Markup.Escape(ex.Message)}[/]");
        }

        Pausar();
    }

    private async Task EditarAsync()
    {
        var id = AnsiConsole.Ask<int>("[yellow]Ingrese el ID del cliente a editar:[/]");
        var cliente = await _clienteService.ObtenerClienteAsync(id);

        if (cliente is null)
        {
            AnsiConsole.MarkupLine("[bold red]No se encontro ningun cliente con ese ID.[/]");
            Pausar();
            return;
        }

        cliente.Nombre = AnsiConsole.Ask("Nuevo nombre:", cliente.Nombre);
        cliente.Cedula = AnsiConsole.Ask("Nueva cedula:", cliente.Cedula);
        cliente.Telefono = AnsiConsole.Ask("Nuevo telefono:", cliente.Telefono);
        cliente.Email = AnsiConsole.Ask("Nuevo correo:", cliente.Email);

        try
        {
            await _clienteService.ActualizarClienteAsync(cliente);
            AnsiConsole.MarkupLine("[bold green]Cliente actualizado correctamente.[/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[bold red]Error: {Markup.Escape(ex.Message)}[/]");
        }

        Pausar();
    }

    private async Task EliminarAsync()
    {
        var id = AnsiConsole.Ask<int>("[red]Ingrese el ID del cliente a eliminar:[/]");
        bool eliminado = await _clienteService.EliminarClienteAsync(id);

        if (eliminado)
            AnsiConsole.MarkupLine("[bold green]Cliente eliminado correctamente.[/]");
        else
            AnsiConsole.MarkupLine("[bold red]No se encontro el cliente especificado.[/]");

        Pausar();
    }

    private static void RenderizarTabla(List<Cliente> clientes)
    {
        if (clientes.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No hay clientes registrados para mostrar.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Nombre");
        table.AddColumn("Cedula");
        table.AddColumn("Telefono");
        table.AddColumn("Email");

        foreach (var c in clientes)
        {
            table.AddRow(
                c.Id.ToString(),
                Markup.Escape(c.Nombre),
                Markup.Escape(c.Cedula),
                Markup.Escape(c.Telefono),
                Markup.Escape(c.Email)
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
