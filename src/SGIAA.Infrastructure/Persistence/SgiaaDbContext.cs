using Microsoft.EntityFrameworkCore;
using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Calendario;
using SGIAA.Domain.Common;
using SGIAA.Domain.Comunicacao;
using SGIAA.Domain.Identity;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;

namespace SGIAA.Infrastructure.Persistence;

public class SgiaaDbContext : DbContext
{
    public SgiaaDbContext(DbContextOptions<SgiaaDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Perfil> Perfis => Set<Perfil>();
    public DbSet<Permissao> Permissoes => Set<Permissao>();
    public DbSet<UsuarioPerfil> UsuarioPerfis => Set<UsuarioPerfil>();
    public DbSet<PerfilPermissao> PerfilPermissoes => Set<PerfilPermissao>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditoriaEvento> AuditoriaEventos => Set<AuditoriaEvento>();
    public DbSet<Instrutor> Instrutores => Set<Instrutor>();
    public DbSet<InstrutorFormacao> InstrutorFormacoes => Set<InstrutorFormacao>();
    public DbSet<InstrutorCurso> InstrutorCursos => Set<InstrutorCurso>();
    public DbSet<InstrutorCertificacao> InstrutorCertificacoes => Set<InstrutorCertificacao>();
    public DbSet<InstrutorExperiencia> InstrutorExperiencias => Set<InstrutorExperiencia>();
    public DbSet<InstrutorQualificacao> InstrutorQualificacoes => Set<InstrutorQualificacao>();
    public DbSet<InstrutorDisponibilidade> InstrutorDisponibilidades => Set<InstrutorDisponibilidade>();
    public DbSet<InstrutorDisciplinaAptidao> InstrutorDisciplinaAptidoes => Set<InstrutorDisciplinaAptidao>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Modulo> Modulos => Set<Modulo>();
    public DbSet<Disciplina> Disciplinas => Set<Disciplina>();
    public DbSet<DisciplinaSequencia> DisciplinaSequencias => Set<DisciplinaSequencia>();
    public DbSet<Ambiente> Ambientes => Set<Ambiente>();
    public DbSet<Recurso> Recursos => Set<Recurso>();
    public DbSet<AmbienteRecurso> AmbienteRecursos => Set<AmbienteRecurso>();
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<TurmaOcorrencia> TurmaOcorrencias => Set<TurmaOcorrencia>();
    public DbSet<PeriodoLetivo> PeriodosLetivos => Set<PeriodoLetivo>();
    public DbSet<FeriadoRecesso> FeriadosRecessos => Set<FeriadoRecesso>();
    public DbSet<Programacao> Programacoes => Set<Programacao>();
    public DbSet<Encontro> Encontros => Set<Encontro>();
    public DbSet<EncontroHistorico> EncontroHistoricos => Set<EncontroHistorico>();
    public DbSet<EmailEnvio> EmailEnvios => Set<EmailEnvio>();
    public DbSet<RequisicaoIdempotente> RequisicoesIdempotentes => Set<RequisicaoIdempotente>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        // O provedor MySql.EntityFrameworkCore lê colunas DATE como DateTime; o conversor
        // garante a materialização correta de DateOnly/DateOnly? em qualquer consulta.
        configurationBuilder.Properties<DateOnly>()
            .HaveConversion<DateOnlyConverter>()
            .HaveColumnType("date");

        configurationBuilder.Properties<DateOnly?>()
            .HaveConversion<NullableDateOnlyConverter>()
            .HaveColumnType("date");

        // O provedor MySql.EntityFrameworkCore lê colunas TIME como TimeSpan; o conversor
        // garante a materialização correta de TimeOnly/TimeOnly? em qualquer consulta.
        configurationBuilder.Properties<TimeOnly>()
            .HaveConversion<TimeOnlyConverter>()
            .HaveColumnType("time");

        configurationBuilder.Properties<TimeOnly?>()
            .HaveConversion<NullableTimeOnlyConverter>()
            .HaveColumnType("time");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("usuario");
            e.Property(u => u.Nome).HasMaxLength(200).IsRequired();
            e.Property(u => u.Email).HasMaxLength(255).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
            e.Property(u => u.ProvedorExterno).HasMaxLength(50);
            e.Property(u => u.IdentificadorExterno).HasMaxLength(255);
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Perfil>(e =>
        {
            e.ToTable("perfil");
            e.Property(p => p.Nome).HasMaxLength(100).IsRequired();
            e.Property(p => p.Descricao).HasMaxLength(500);
            e.HasIndex(p => p.Nome).IsUnique();
        });

        modelBuilder.Entity<Permissao>(e =>
        {
            e.ToTable("permissao");
            e.Property(p => p.Nome).HasMaxLength(200).IsRequired();
            e.Property(p => p.Descricao).HasMaxLength(500);
            e.HasIndex(p => p.Nome).IsUnique();
        });

        modelBuilder.Entity<UsuarioPerfil>(e =>
        {
            e.ToTable("usuario_perfil");
            e.HasKey(up => new { up.UsuarioId, up.PerfilId });
            e.HasOne(up => up.Usuario).WithMany(u => u.Perfis).HasForeignKey(up => up.UsuarioId);
            e.HasOne(up => up.Perfil).WithMany(p => p.Usuarios).HasForeignKey(up => up.PerfilId);
        });

        modelBuilder.Entity<PerfilPermissao>(e =>
        {
            e.ToTable("perfil_permissao");
            e.HasKey(pp => new { pp.PerfilId, pp.PermissaoId });
            e.HasOne(pp => pp.Perfil).WithMany(p => p.Permissoes).HasForeignKey(pp => pp.PerfilId);
            e.HasOne(pp => pp.Permissao).WithMany(p => p.Perfis).HasForeignKey(pp => pp.PermissaoId);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_token");
            e.Property(rt => rt.Token).HasMaxLength(500).IsRequired();
            e.HasIndex(rt => rt.Token);
            e.HasOne(rt => rt.Usuario).WithMany(u => u.RefreshTokens).HasForeignKey(rt => rt.UsuarioId);
        });

        modelBuilder.Entity<AuditoriaEvento>(e =>
        {
            e.ToTable("auditoria_evento");
            e.Property(a => a.Modulo).HasMaxLength(100).IsRequired();
            e.Property(a => a.Operacao).HasMaxLength(100).IsRequired();
            e.Property(a => a.Entidade).HasMaxLength(100);
            e.Property(a => a.RegistroId).HasMaxLength(100);
            e.Property(a => a.Resultado).HasMaxLength(200);
            e.Property(a => a.CorrelacaoId).HasMaxLength(100);
            e.HasIndex(a => new { a.Modulo, a.DataHoraUtc });
        });

        modelBuilder.Entity<Instrutor>(e =>
        {
            e.ToTable("instrutor");
            e.Property(i => i.NomeCompleto).HasMaxLength(200).IsRequired();
            e.Property(i => i.TelefonePessoal).HasMaxLength(30);
            e.Property(i => i.TelefoneAdicional).HasMaxLength(30);
            e.Property(i => i.EmailPessoal).HasMaxLength(255);
            e.Property(i => i.EmailCorporativo).HasMaxLength(255);
            e.Property(i => i.Escolaridade).HasMaxLength(100);
        });

        modelBuilder.Entity<InstrutorFormacao>(e =>
        {
            e.ToTable("instrutor_formacao");
            e.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
            e.Property(x => x.Instituicao).HasMaxLength(200);
            e.Property(x => x.Descricao).HasMaxLength(1000);
            e.HasOne(x => x.Instrutor).WithMany().HasForeignKey(x => x.InstrutorId);
        });

        modelBuilder.Entity<InstrutorCurso>(e =>
        {
            e.ToTable("instrutor_curso");
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.Instituicao).HasMaxLength(200);
            e.Property(x => x.Descricao).HasMaxLength(1000);
            e.HasOne(x => x.Instrutor).WithMany().HasForeignKey(x => x.InstrutorId);
        });

        modelBuilder.Entity<InstrutorCertificacao>(e =>
        {
            e.ToTable("instrutor_certificacao");
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.Instituicao).HasMaxLength(200);
            e.Property(x => x.Descricao).HasMaxLength(1000);
            e.HasOne(x => x.Instrutor).WithMany().HasForeignKey(x => x.InstrutorId);
        });

        modelBuilder.Entity<InstrutorExperiencia>(e =>
        {
            e.ToTable("instrutor_experiencia");
            e.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
            e.Property(x => x.Instituicao).HasMaxLength(200);
            e.Property(x => x.Descricao).HasMaxLength(1000);
            e.HasOne(x => x.Instrutor).WithMany().HasForeignKey(x => x.InstrutorId);
        });

        modelBuilder.Entity<InstrutorQualificacao>(e =>
        {
            e.ToTable("instrutor_qualificacao");
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.Instituicao).HasMaxLength(200);
            e.Property(x => x.Descricao).HasMaxLength(1000);
            e.HasOne(x => x.Instrutor).WithMany().HasForeignKey(x => x.InstrutorId);
        });

        modelBuilder.Entity<InstrutorDisponibilidade>(e =>
        {
            e.ToTable("instrutor_disponibilidade");
            e.HasOne(x => x.Instrutor).WithMany(i => i.Disponibilidades).HasForeignKey(x => x.InstrutorId);
        });

        modelBuilder.Entity<InstrutorDisciplinaAptidao>(e =>
        {
            e.ToTable("instrutor_disciplina_aptidao");
            e.HasIndex(x => new { x.InstrutorId, x.DisciplinaId }).IsUnique();
            e.HasOne(x => x.Instrutor).WithMany().HasForeignKey(x => x.InstrutorId);
            e.HasOne(x => x.Disciplina).WithMany().HasForeignKey(x => x.DisciplinaId);
        });

        modelBuilder.Entity<Curso>(e =>
        {
            e.ToTable("curso");
            e.Property(c => c.Nome).HasMaxLength(200).IsRequired();
            e.Property(c => c.Descricao).HasMaxLength(1000);
        });

        modelBuilder.Entity<Modulo>(e =>
        {
            e.ToTable("modulo");
            e.Property(m => m.Nome).HasMaxLength(200).IsRequired();
            e.Property(m => m.Descricao).HasMaxLength(1000);
            e.HasOne(m => m.Curso).WithMany(c => c.Modulos).HasForeignKey(m => m.CursoId);
        });

        modelBuilder.Entity<Disciplina>(e =>
        {
            e.ToTable("disciplina");
            e.Property(d => d.Nome).HasMaxLength(200).IsRequired();
            e.Property(d => d.Descricao).HasMaxLength(1000);
            e.HasOne(d => d.Modulo).WithMany(m => m.Disciplinas).HasForeignKey(d => d.ModuloId);
        });

        modelBuilder.Entity<DisciplinaSequencia>(e =>
        {
            e.ToTable("disciplina_sequencia");
            e.HasIndex(x => new { x.CursoId, x.DisciplinaId }).IsUnique();
            e.HasOne(x => x.Curso).WithMany().HasForeignKey(x => x.CursoId);
            e.HasOne(x => x.Disciplina).WithMany().HasForeignKey(x => x.DisciplinaId);
        });

        modelBuilder.Entity<Ambiente>(e =>
        {
            e.ToTable("ambiente");
            e.Property(a => a.Nome).HasMaxLength(200).IsRequired();
            e.Property(a => a.Descricao).HasMaxLength(1000);
        });

        modelBuilder.Entity<Recurso>(e =>
        {
            e.ToTable("recurso");
            e.Property(r => r.Nome).HasMaxLength(100).IsRequired();
            e.HasIndex(r => r.Nome).IsUnique();
        });

        modelBuilder.Entity<AmbienteRecurso>(e =>
        {
            e.ToTable("ambiente_recurso");
            e.HasKey(x => new { x.AmbienteId, x.RecursoId });
            e.HasOne(x => x.Ambiente).WithMany(a => a.Recursos).HasForeignKey(x => x.AmbienteId);
            e.HasOne(x => x.Recurso).WithMany(r => r.Ambientes).HasForeignKey(x => x.RecursoId);
        });

        modelBuilder.Entity<Turma>(e =>
        {
            e.ToTable("turma");
            e.Property(t => t.Codigo).HasMaxLength(50).IsRequired();
            e.HasIndex(t => t.Codigo).IsUnique();
            e.HasOne(t => t.Curso).WithMany().HasForeignKey(t => t.CursoId);
            e.HasOne(t => t.PeriodoLetivo).WithMany(p => p.Turmas).HasForeignKey(t => t.PeriodoLetivoId);
        });

        modelBuilder.Entity<TurmaOcorrencia>(e =>
        {
            e.ToTable("turma_ocorrencia");
            e.Property(o => o.Descricao).HasMaxLength(TurmaOcorrencia.LimiteDescricao).IsRequired();
            e.HasIndex(o => new { o.TurmaId, o.DataOcorrencia, o.Id });
            e.HasOne(o => o.Turma).WithMany(t => t.Ocorrencias).HasForeignKey(o => o.TurmaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(o => o.Instrutor).WithMany().HasForeignKey(o => o.InstrutorId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<PeriodoLetivo>(e =>
        {
            e.ToTable("periodo_letivo");
            e.Property(p => p.Nome).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<FeriadoRecesso>(e =>
        {
            e.ToTable("feriado_recesso");
            e.Property(f => f.Nome).HasMaxLength(200).IsRequired();
            e.Property(f => f.Descricao).HasMaxLength(1000);
            e.HasIndex(f => f.DataInicio);
        });

        modelBuilder.Entity<Programacao>(e =>
        {
            e.ToTable("programacao");
            e.Property(p => p.DiasSemana)
                .HasConversion(
                    v => string.Join(",", v.Select(d => (int)d)),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => (SGIAA.Domain.Enums.DiaSemana)int.Parse(x))
                        .ToList());
            e.HasOne(p => p.Curso).WithMany().HasForeignKey(p => p.CursoId);
            e.HasOne(p => p.Disciplina).WithMany().HasForeignKey(p => p.DisciplinaId);
            e.HasOne(p => p.Turma).WithMany().HasForeignKey(p => p.TurmaId);
            e.HasOne(p => p.Instrutor).WithMany().HasForeignKey(p => p.InstrutorId);
            e.HasOne(p => p.Ambiente).WithMany().HasForeignKey(p => p.AmbienteId);
            e.HasIndex(p => new { p.TurmaId, p.DataInicial, p.DataFinal });
            e.Property(p => p.Versao).IsConcurrencyToken();
        });

        modelBuilder.Entity<RequisicaoIdempotente>(e =>
        {
            e.ToTable("idempotencia_requisicao");
            e.Property(r => r.Chave).HasMaxLength(100).IsRequired();
            e.Property(r => r.Endpoint).HasMaxLength(200).IsRequired();
            e.HasIndex(r => new { r.Endpoint, r.Chave }).IsUnique();
        });

        modelBuilder.Entity<Encontro>(e =>
        {
            e.ToTable("encontro");
            e.HasOne(x => x.Programacao).WithMany(p => p.Encontros).HasForeignKey(x => x.ProgramacaoId);
            e.HasOne(x => x.Instrutor).WithMany().HasForeignKey(x => x.InstrutorId);
            e.HasOne(x => x.Ambiente).WithMany().HasForeignKey(x => x.AmbienteId);
            e.HasIndex(x => new { x.Data, x.InstrutorId });
            e.HasIndex(x => x.Data);
        });

        modelBuilder.Entity<EncontroHistorico>(e =>
        {
            e.ToTable("encontro_historico");
            e.Property(h => h.Descricao).HasMaxLength(1000).IsRequired();
            e.HasOne(h => h.Encontro).WithMany(x => x.Historico).HasForeignKey(h => h.EncontroId);
            e.HasIndex(h => h.EncontroId);
        });

        modelBuilder.Entity<EmailEnvio>(e =>
        {
            e.ToTable("email_envio");
            e.Property(x => x.DisciplinaNome).HasMaxLength(200).IsRequired();
            e.Property(x => x.EnderecoDestino).HasMaxLength(255).IsRequired();
            e.Property(x => x.EmailsCopia).HasMaxLength(1000);
            e.Property(x => x.Assunto).HasMaxLength(300).IsRequired();
            e.Property(x => x.Corpo).IsRequired();
            e.Property(x => x.Observacoes).HasMaxLength(1000);
            e.Property(x => x.DetalheFalha).HasMaxLength(1000);
            e.HasOne(x => x.Instrutor).WithMany().HasForeignKey(x => x.InstrutorId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Programacao).WithMany().HasForeignKey(x => x.ProgramacaoId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Disciplina).WithMany().HasForeignKey(x => x.DisciplinaId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.UsuarioResponsavel).WithMany().HasForeignKey(x => x.UsuarioResponsavelId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => new { x.InstrutorId, x.DataHoraUtc });
            e.HasIndex(x => x.ProgramacaoId);
        });

        SnakeCaseNamingConvention.Apply(modelBuilder);
    }
}
