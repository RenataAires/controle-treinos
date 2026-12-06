using System.ComponentModel.DataAnnotations;
using api.Dtos;
using api.Models;
using api.Repositories;

namespace api.Services;

public class TreinoService
{
    private readonly TreinoRepository _repository;

    public TreinoService(TreinoRepository repository)
    {
        _repository = repository;
    }

    public async Task<TreinoRespostaDTO> CriarAsync(
        CriarTreinoDTO dto,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            throw new ValidationException("Informe o nome do treino.");
        }

        var series = ValidarEMontarSeries(dto.Series);

        var nomesExercicios = await ValidarExerciciosDaUsuariaAsync(
            usuariaId, series, cancellationToken);

        var treino = new Treino
        {
            UsuariaId = usuariaId,
            Nome = dto.Nome.Trim(),
            Observacoes = dto.Observacoes,
            Series = series
        };

        await _repository.AdicionarAsync(treino, cancellationToken);

        return ParaResposta(treino, serie => nomesExercicios[serie.ExercicioId]);
    }

    public async Task<List<TreinoRespostaDTO>> ListarAsync(
        int usuariaId,
        CancellationToken cancellationToken)
    {
        var treinos = await _repository.ListarPorUsuariaAsync(
            usuariaId, cancellationToken);

        return treinos
            .Select(treino => ParaResposta(treino, serie => serie.Exercicio.Nome))
            .ToList();
    }

    public async Task<TreinoRespostaDTO?> BuscarPorIdAsync(
        int treinoId,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        var treino = await _repository.BuscarPorIdEUsuariaAsync(
            treinoId, usuariaId, cancellationToken);

        if (treino is null)
        {
            return null;
        }

        return ParaResposta(treino, serie => serie.Exercicio.Nome);
    }

    public async Task<TreinoRespostaDTO?> AtualizarAsync(
        int treinoId,
        AtualizarTreinoDTO dto,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        var treinoExistente = await _repository.BuscarPorIdEUsuariaAsync(
            treinoId, usuariaId, cancellationToken);

        if (treinoExistente is null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            throw new ValidationException("Informe o nome do treino.");
        }

        var series = ValidarEMontarSeries(dto.Series);

        await ValidarExerciciosDaUsuariaAsync(
            usuariaId, series, cancellationToken);

        var treinoAtualizado = await _repository.AtualizarAsync(
            treinoId,
            usuariaId,
            dto.Nome.Trim(),
            dto.Observacoes,
            series,
            cancellationToken);

        if (treinoAtualizado is null)
        {
            return null;
        }

        return ParaResposta(treinoAtualizado, serie => serie.Exercicio.Nome);
    }

        public Task<bool> DesativarAsync(
        int treinoId,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        return _repository.DesativarAsync(
            treinoId, usuariaId, cancellationToken);
    }
    private async Task<Dictionary<int, string>> ValidarExerciciosDaUsuariaAsync(
        int usuariaId,
        List<SerieTreino> series,
        CancellationToken cancellationToken)
    {
        int[] exercicioIds = series
            .Select(serie => serie.ExercicioId)
            .Distinct()
            .ToArray();

        var nomesExercicios = await _repository.BuscarNomesDosExerciciosAsync(
            usuariaId, exercicioIds, cancellationToken);

        if (nomesExercicios.Count != exercicioIds.Length)
        {
            throw new ValidationException(
                "Um ou mais exercícios informados estão indisponíveis para esta conta.");
        }

        return nomesExercicios;
    }
    private static List<SerieTreino> ValidarEMontarSeries(
        List<SerieTreinoDTO>? seriesInformadas)
    {
        if (seriesInformadas is not { Count: > 0 })
        {
            throw new ValidationException("O treino deve ter pelo menos uma série.");
        }

        var ordensUsadas = new HashSet<int>();
        var series = new List<SerieTreino>();

        foreach (var serie in seriesInformadas)
        {
            if (serie is null
                || serie.ExercicioId is not int exercicioId
                || serie.Ordem is not int ordem
                || serie.RepeticoesAlvo is not int repeticoesAlvo
                || serie.CargaSugerida is not decimal cargaSugerida)
            {
                throw new ValidationException(
                    "Informe o exercício, a ordem, as repetições e a carga de cada série.");
            }

            if (!ordensUsadas.Add(ordem))
            {
                throw new ValidationException(
                    "A ordem de cada série deve ser única dentro do treino.");
            }

            if (repeticoesAlvo < 1 || repeticoesAlvo > 100)
            {
                throw new ValidationException(
                    "As repetições alvo devem estar entre 1 e 100.");
            }

            if (cargaSugerida < 0)
            {
                throw new ValidationException(
                    "A carga sugerida deve ser maior ou igual a zero.");
            }

            series.Add(new SerieTreino
            {
                ExercicioId = exercicioId,
                Ordem = ordem,
                RepeticoesAlvo = repeticoesAlvo,
                CargaSugerida = cargaSugerida
            });
        }

        return series;
    }

    private static TreinoRespostaDTO ParaResposta(
        Treino treino,
        Func<SerieTreino, string> obterNomeExercicio)
    {
        return new TreinoRespostaDTO
        {
            Id = treino.Id,
            Nome = treino.Nome,
            Observacoes = treino.Observacoes,
            Series = treino.Series
                .OrderBy(serie => serie.Ordem)
                .Select(serie => new SerieTreinoRespostaDTO
                {
                    Id = serie.Id,
                    ExercicioId = serie.ExercicioId,
                    NomeExercicio = obterNomeExercicio(serie),
                    Ordem = serie.Ordem,
                    RepeticoesAlvo = serie.RepeticoesAlvo,
                    CargaSugerida = serie.CargaSugerida
                })
                .ToList()
        };
    }
}