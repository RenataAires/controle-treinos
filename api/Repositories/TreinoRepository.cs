using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories;

public class TreinoRepository
{
    private readonly AppDbContext _context;

    public TreinoRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Dictionary<int, string>> BuscarNomesDosExerciciosAsync(
        int usuariaId,
        int[] exercicioIds,
        CancellationToken cancellationToken)
    {
        return _context.Exercicios
            .Where(exercicio => exercicio.UsuariaId == usuariaId
                && exercicioIds.Contains(exercicio.Id))
            .Select(exercicio => new { exercicio.Id, exercicio.Nome })
            .ToDictionaryAsync(
                exercicio => exercicio.Id,
                exercicio => exercicio.Nome,
                cancellationToken);
    }

    public Task<List<Treino>> ListarPorUsuariaAsync(
        int usuariaId,
        CancellationToken cancellationToken)
    {
        return _context.Treinos
            .AsNoTracking()
            .Where(treino => treino.UsuariaId == usuariaId && treino.Ativo)
            .Include(treino => treino.Series.Where(serie => serie.Ativa))
            .ThenInclude(serie => serie.Exercicio)
            .OrderBy(treino => treino.Id)
            .ToListAsync(cancellationToken);
    }
    public async Task AdicionarAsync(
        Treino treino,
        CancellationToken cancellationToken)
    {
        _context.Treinos.Add(treino);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<Treino?> BuscarPorIdEUsuariaAsync(
        int treinoId,
        int usuariaId,
        CancellationToken cancellationToken)
    {

        return _context.Treinos
            .AsNoTracking()
            .Include(treino => treino.Series.Where(serie => serie.Ativa))
            .ThenInclude(serie => serie.Exercicio)
            .FirstOrDefaultAsync(
            treino => treino.Id == treinoId
                && treino.UsuariaId == usuariaId
                && treino.Ativo,
            cancellationToken);
    }

    public async Task<Treino?> AtualizarAsync(
        int treinoId,
        int usuariaId,
        string nome,
        string? observacoes,
        List<SerieTreino> series,
        CancellationToken cancellationToken)
    {
        await using var transacao =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        var treino = await _context.Treinos
            .Include(treino => treino.Series.Where(serie => serie.Ativa))
            .FirstOrDefaultAsync(
                treino => treino.Id == treinoId
                    && treino.UsuariaId == usuariaId
                    && treino.Ativo,
                cancellationToken);

        if (treino is null)
        {
            return null;
        }

        treino.Nome = nome;
        treino.Observacoes = observacoes;

        var seriesPendentes = series.ToDictionary(serie => serie.Ordem);

        foreach (var serieAtual in treino.Series)
        {
            if (seriesPendentes.TryGetValue(serieAtual.Ordem, out var serieEnviada)
                && serieAtual.ExercicioId == serieEnviada.ExercicioId
                && serieAtual.RepeticoesAlvo == serieEnviada.RepeticoesAlvo
                && serieAtual.CargaSugerida == serieEnviada.CargaSugerida)
            {
                seriesPendentes.Remove(serieAtual.Ordem);
                continue;
            }

            serieAtual.Ativa = false;
        }

        await _context.SaveChangesAsync(cancellationToken);

        foreach (var serieNova in seriesPendentes.Values)
        {
            serieNova.TreinoId = treino.Id;
            _context.SeriesTreino.Add(serieNova);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var treinoAtualizado = await BuscarPorIdEUsuariaAsync(
            treinoId, usuariaId, cancellationToken);

        await transacao.CommitAsync(cancellationToken);

        return treinoAtualizado;
    }

    public async Task<bool> DesativarAsync(
        int treinoId,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        int linhasAfetadas = await _context.Treinos
            .Where(treino => treino.Id == treinoId
                && treino.UsuariaId == usuariaId
                && treino.Ativo)
            .ExecuteUpdateAsync(
                alteracoes => alteracoes.SetProperty(treino => treino.Ativo, false),
                cancellationToken);

        return linhasAfetadas > 0;
    }
}