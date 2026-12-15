using Spectre.Console;

namespace FarmaciaApp.Screens;

public class MainScreen
{
    private readonly ClienteScreen _clienteScreen;
    private readonly ProductoScreen _productoScreen;

    public MainScreen(ClienteScreen clienteScreen, ProductoScreen productoScreen)
    {
        _clienteScreen = clienteScreen;
        _productoScreen = productoScreen;
    }

    public async Task IniciarAsync()
    {
        bool salir = false;
        while (!salir)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(
                new FigletText("FarmaciaApp")
                    .LeftJustified()
                    .Color(Color.Teal));

            AnsiConsole.MarkupLine("[grey]Sistema de Gestion Farmaceutica - Entity Framework Core + SQLite[/]\n");

            var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold yellow]Menu Principal - Seleccione un modulo:[/]")
                    .AddChoices(
                        "1. Gestion de Clientes",
                        "2. Gestion de Productos",
                        "0. Salir del sistema"
                    ));

            switch (opcion[0])
            {
                case '1':
                    await _clienteScreen.MostrarMenuAsync();
                    break;
                case '2':
                    await _productoScreen.MostrarMenuAsync();
                    break;
                case '0':
                    salir = true;
                    AnsiConsole.MarkupLine("[bold teal]Hasta luego![/]");
                    break;
            }
        }
    }
}
