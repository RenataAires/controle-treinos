using Microsoft.EntityFrameworkCore;
using api.Models;

namespace api.Data;

public class AppDbContext : DbContext
{
    public DbSet<Usuaria> Usuarias { get; set; }
    public DbSet<Exercicio> Exercicios { get; set; }
    public DbSet<Treino> Treinos { get; set; }
    public DbSet<SerieTreino> SeriesTreino { get; set; }
    public DbSet<Sessao> Sessoes { get; set; }
    public DbSet<RegistroSerie> RegistrosSerie { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuaria>(entity =>
        {
            entity.HasKey(usuaria => usuaria.Id);
            entity.Property(usuaria => usuaria.Nome).IsRequired();
            entity.Property(usuaria => usuaria.Email).IsRequired();
            entity.HasIndex(usuaria => usuaria.Email).IsUnique();
            entity.Property(usuaria => usuaria.SenhaHash).IsRequired();
        });

        modelBuilder.Entity<Exercicio>(entity =>
        {
            entity.HasKey(exercicio => exercicio.Id);
            entity.Property(exercicio => exercicio.Nome).IsRequired().HasMaxLength(60);
            entity.ToTable(tabela => tabela.HasCheckConstraint("CK_Exercicio_Nome_Minimo","length(Nome) >= 2 AND length(Nome) <= 60"));
            entity.Property(exercicio => exercicio.GrupoMuscular).IsRequired();

            entity.HasOne(exercicio => exercicio.Usuaria)
                .WithMany(usuaria => usuaria.Exercicios)
                .HasForeignKey(exercicio => exercicio.UsuariaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Treino>(entity =>
        {
            entity.HasKey(treino => treino.Id);
            entity.Property(treino => treino.Nome).IsRequired();
            entity.Property(treino => treino.Observacoes).IsRequired(false);
            entity.Property(treino => treino.Ativo).IsRequired().HasDefaultValue(true);

            entity.HasOne(treino => treino.Usuaria)
                .WithMany(usuaria => usuaria.Treinos)
                .HasForeignKey(treino => treino.UsuariaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SerieTreino>(entity =>
        {
            entity.HasKey(serie => serie.Id);
            entity.Property(serie => serie.Ordem).IsRequired();
            entity.Property(serie => serie.RepeticoesAlvo).IsRequired();
            entity.Property(serie => serie.CargaSugerida).IsRequired();
            entity.Property(serie => serie.Ativa).IsRequired().HasDefaultValue(true);

            entity.HasIndex(serie => new { serie.TreinoId, serie.Ordem })
                .IsUnique()
                .HasFilter("\"Ativa\" = 1");

            entity.HasOne(serie => serie.Treino)
                .WithMany(treino => treino.Series)
                .HasForeignKey(serie => serie.TreinoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(serie => serie.Exercicio)
                .WithMany(exercicio => exercicio.Series)
                .HasForeignKey(serie => serie.ExercicioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Sessao>(entity =>
        {
            entity.HasKey(sessao => sessao.Id);
            entity.Property(sessao => sessao.DataRealizacao).IsRequired();

            entity.HasOne(sessao => sessao.Treino)
                .WithMany(treino => treino.Sessoes)
                .HasForeignKey(sessao => sessao.TreinoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RegistroSerie>(entity =>
        {
            entity.HasKey(registro => registro.Id);
            entity.Property(registro => registro.CargaReal).IsRequired(false);
            entity.Property(registro => registro.RepeticoesReal).IsRequired(false);

            entity.HasOne(registro => registro.Sessao)
                .WithMany(sessao => sessao.Registros)
                .HasForeignKey(registro => registro.SessaoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(registro => registro.SerieTreino)
                .WithMany(serie => serie.Registros)
                .HasForeignKey(registro => registro.SerieTreinoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}