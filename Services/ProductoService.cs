using FarmaciaApp.Models;
using FarmaciaApp.Repository;

namespace FarmaciaApp.Services;

public class ProductoService
{
    private readonly ProductoRepository _repository;

    public ProductoService(ProductoRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Producto>> ListarProductosAsync() => _repository.ObtenerTodosAsync();

    public Task<Producto?> ObtenerProductoAsync(int id) => _repository.ObtenerPorIdAsync(id);

    public Task<List<Producto>> BuscarProductosAsync(string termino) => _repository.BuscarPorNombreAsync(termino);

    public async Task RegistrarProductoAsync(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
            throw new ArgumentException("El nombre del producto es obligatorio.");

        if (producto.Precio < 0)
            throw new ArgumentException("El precio no puede ser negativo.");

        if (producto.Stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.");

        await _repository.AgregarAsync(producto);
    }

    public async Task ActualizarProductoAsync(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
            throw new ArgumentException("El nombre del producto es obligatorio.");

        if (producto.Precio < 0 || producto.Stock < 0)
            throw new ArgumentException("El precio y el stock deben ser valores positivos.");

        await _repository.ActualizarAsync(producto);
    }

    public async Task<bool> EliminarProductoAsync(int id)
    {
        var producto = await _repository.ObtenerPorIdAsync(id);
        if (producto is null)
            return false;

        await _repository.EliminarAsync(producto);
        return true;
    }
}
