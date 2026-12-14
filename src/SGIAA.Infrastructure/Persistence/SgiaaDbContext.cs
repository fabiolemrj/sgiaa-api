using Microsoft.EntityFrameworkCore;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Identity;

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

        SnakeCaseNamingConvention.Apply(modelBuilder);
    }
}
