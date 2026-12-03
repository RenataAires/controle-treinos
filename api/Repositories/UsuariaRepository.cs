using api.Data;
using api.Models;
using api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories;

public class UsuariaRepository : IUsuariaRepository
{
    private readonly AppDbContext _context;

    public UsuariaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> EmailExisteAsync(string email)
    {
        return await _context.Usuarias.AnyAsync(usuaria => usuaria.Email == email);
    }

    public async Task<Usuaria?> BuscarPorEmailAsync(string email)
    {
        return await _context.Usuarias.FirstOrDefaultAsync(usuaria => usuaria.Email == email);
    }

    public async Task AdicionarAsync(Usuaria usuaria)
    {
        await _context.Usuarias.AddAsync(usuaria);
        await _context.SaveChangesAsync();
    }
}