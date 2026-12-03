using api.Data;
using api.Models;

namespace api.Repositories;

public class ExercicioRepository
{
    private readonly AppDbContext _context;

    public ExercicioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        Exercicio exercicio,
        CancellationToken cancellationToken)
    {
        _context.Exercicios.Add(exercicio);
        await _context.SaveChangesAsync(cancellationToken);
    }
}