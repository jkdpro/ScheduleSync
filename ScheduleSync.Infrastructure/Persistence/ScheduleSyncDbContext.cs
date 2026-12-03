using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace ScheduleSync.Infrastructure.Persistence
{
    public sealed class ScheduleSyncDbContext : DbContext
    {
        static ScheduleSyncDbContext()
        {
            // Runs once per application domain; startup explicitly initializes the database instead of EF.
            Database.SetInitializer<ScheduleSyncDbContext>(null);
        }

        public ScheduleSyncDbContext()
            : base("name=ScheduleSync")
        {
        }

        public DbSet<Stop> Stops { get; set; }

        public DbSet<StopGroup> StopGroups { get; set; }

        public DbSet<TarifZone> TarifZones { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Stop>().Property(stop => stop.StopId)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            modelBuilder.Entity<Stop>().Property(stop => stop.UpdatedAt)
                .HasColumnType("datetime2").HasPrecision(3);
            modelBuilder.Entity<StopGroup>().Property(group => group.UpdatedAt)
                .HasColumnType("datetime2").HasPrecision(3);
            modelBuilder.Entity<TarifZone>().Property(zone => zone.UpdatedAt)
                .HasColumnType("datetime2").HasPrecision(3);

            modelBuilder.Entity<Stop>()
                .HasRequired(stop => stop.StopGroup)
                .WithMany(group => group.Stops)
                .HasForeignKey(stop => stop.StopGroupId)
                .WillCascadeOnDelete(false);
            modelBuilder.Entity<StopGroup>()
                .HasRequired(group => group.TarifZone)
                .WithMany(zone => zone.StopGroups)
                .HasForeignKey(group => group.TarifZoneInternalId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
