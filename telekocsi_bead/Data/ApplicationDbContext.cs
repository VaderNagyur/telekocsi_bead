using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using telekocsi_bead.Models;

namespace telekocsi_bead.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Location> Locations => Set<Location>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Ride> Rides => Set<Ride>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<AppSetting> AppSettings => Set<AppSetting>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Ride -> Location (From / To) kapcsolatok
            builder.Entity<Ride>()
                .HasOne(r => r.FromLocation)
                .WithMany()
                .HasForeignKey(r => r.FromLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ride>()
                .HasOne(r => r.ToLocation)
                .WithMany()
                .HasForeignKey(r => r.ToLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ride -> Reservation (1:N)
            builder.Entity<Reservation>()
                .HasOne(r => r.Ride)
                .WithMany(x => x.Reservations)
                .HasForeignKey(r => r.RideId);

            // AppSetting: 1 rekord alapból (Ft/km)
            builder.Entity<AppSetting>().HasData(
                new AppSetting { Id = 1, PricePerKm = 60 }
            );

            builder.Entity<Ride>()
                .Property(r => r.DepartureTime)
                .HasColumnType("timestamp without time zone");

            builder.Entity<Reservation>()
                .Property(r => r.CreatedAt)
                .HasColumnType("timestamp without time zone");

        }
    }
}
