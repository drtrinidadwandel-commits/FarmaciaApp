using FarmaciaApp.Models;
using FarmaciaApp.Repository;

namespace FarmaciaApp.Services;

public class ClienteService
{
    private readonly ClienteRepository _repository;

    public ClienteService(ClienteRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Cliente>> ListarClientesAsync() => _repository.ObtenerTodosAsync();

    public Task<Cliente?> ObtenerClienteAsync(int id) => _repository.ObtenerPorIdAsync(id);

    public Task<List<Cliente>> BuscarClientesAsync(string termino) => _repository.BuscarPorNombreAsync(termino);

    public async Task RegistrarClienteAsync(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nombre))
            throw new ArgumentException("El nombre del cliente es obligatorio.");

        if (string.IsNullOrWhiteSpace(cliente.Cedula))
            throw new ArgumentException("La cedula del cliente es obligatoria.");

        await _repository.AgregarAsync(cliente);
    }

    public async Task ActualizarClienteAsync(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nombre))
            throw new ArgumentException("El nombre del cliente es obligatorio.");

        await _repository.ActualizarAsync(cliente);
    }

    public async Task<bool> EliminarClienteAsync(int id)
    {
        var cliente = await _repository.ObtenerPorIdAsync(id);
        if (cliente is null)
            return false;

        await _repository.EliminarAsync(cliente);
        return true;
    }
}
