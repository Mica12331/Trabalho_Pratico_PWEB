using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyHotels.Gestao.Data.Entities;

namespace MyHotels.Gestao.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Hotel> Hoteis { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Alojamento> Alojamentos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<ItemReserva> ItensReserva { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Evita erros de múltiplos caminhos de eliminação em cascata no SQL Server
            builder.Entity<Reserva>()
                .HasOne(r => r.Hotel)
                .WithMany()
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ItemReserva>()
                .HasOne(i => i.Alojamento)
                .WithMany(a => a.ItensReserva)
                .HasForeignKey(i => i.AlojamentoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}