using FarmaciaApp.Database;
using FarmaciaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaApp.Repository;

public class ClienteRepository
{
    private readonly FarmaciaDbContext _context;

    public ClienteRepository(FarmaciaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> ObtenerTodosAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        return await _context.Clientes.FindAsync(id);
    }

    public async Task<List<Cliente>> BuscarPorNombreAsync(string termino)
    {
        return await _context.Clientes
            .AsNoTracking()
            .Where(c => EF.Functions.Like(c.Nombre, $"%{termino}%") || EF.Functions.Like(c.Cedula, $"%{termino}%"))
            .ToListAsync();
    }

    public async Task AgregarAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }
}
