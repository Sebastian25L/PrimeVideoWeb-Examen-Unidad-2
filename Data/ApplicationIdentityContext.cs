using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrimeVideoWeb.Models;

namespace PrimeVideoWeb.Data;

public sealed class ApplicationIdentityContext : IdentityDbContext<IdentityUser>
{
    public ApplicationIdentityContext(DbContextOptions<ApplicationIdentityContext> options)
        : base(options) { }

    public DbSet<Favorito> Favoritos => Set<Favorito>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Favorito>(e =>
        {
            e.ToTable("favorito");
            e.HasIndex(f => new { f.UsuarioId, f.ContenidoId }).IsUnique();
            e.HasOne(f => f.Usuario)
             .WithMany()
             .HasForeignKey(f => f.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}