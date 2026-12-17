using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Data
{
    public class AgenciaTurismoContext : DbContext
    {
        public AgenciaTurismoContext(
            DbContextOptions<AgenciaTurismoContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Reserva> Reservas { get; set; }

        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }

        public DbSet<PaisDestino> PaisesDestino { get; set; }

        public DbSet<CidadeDestino> CidadesDestino { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacionamento 1:N entre país e cidades
            modelBuilder.Entity<CidadeDestino>()
                .HasOne(c => c.PaisDestino)
                .WithMany(p => p.Cidades)
                .HasForeignKey(c => c.PaisDestinoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento 1:N entre cliente e reservas
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento 1:N entre pacote e reservas
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.PacoteTuristico)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento N:N entre pacotes e cidades
            modelBuilder.Entity<PacoteTuristico>()
                .HasMany(p => p.Destinos)
                .WithMany(c => c.PacotesTuristicos)
                .UsingEntity("PacoteDestino");

            // E-mail único
            modelBuilder.Entity<Cliente>()
                .Property(c => c.Email)
                .UseCollation("NOCASE");

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Email)
                .IsUnique();

            // Impedir reservas duplicadas
            modelBuilder.Entity<Reserva>()
                .HasIndex(r => new
                {
                    r.ClienteId,
                    r.PacoteTuristicoId,
                    r.DataReserva
                })
                .IsUnique();

            // Exclusão das cidades

            modelBuilder.Entity<CidadeDestino>()
                .HasQueryFilter(c => c.DeletedAt == null);
        }
    }
}