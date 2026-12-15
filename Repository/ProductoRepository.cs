using FarmaciaApp.Database;
using FarmaciaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaApp.Repository;

public class ProductoRepository
{
    private readonly FarmaciaDbContext _context;

    public ProductoRepository(FarmaciaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Producto>> ObtenerTodosAsync()
    {
        return await _context.Productos
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<Producto?> ObtenerPorIdAsync(int id)
    {
        return await _context.Productos.FindAsync(id);
    }

    public async Task<List<Producto>> BuscarPorNombreAsync(string termino)
    {
        return await _context.Productos
            .AsNoTracking()
            .Where(p => EF.Functions.Like(p.Nombre, $"%{termino}%") || EF.Functions.Like(p.Categoria, $"%{termino}%"))
            .ToListAsync();
    }

    public async Task AgregarAsync(Producto producto)
    {
        await _context.Productos.AddAsync(producto);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Producto producto)
    {
        _context.Productos.Update(producto);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Producto producto)
    {
        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();
    }
}
