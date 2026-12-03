using System.Data.Entity.Migrations;

namespace ScheduleSync.Infrastructure.Persistence
{
    internal sealed class ScheduleSyncDbMigrationsConfiguration : DbMigrationsConfiguration<ScheduleSyncDbContext>
    {
        public ScheduleSyncDbMigrationsConfiguration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
            ContextKey = "ScheduleSync.Infrastructure.Persistence.ScheduleSyncDbContext";
        }
    }
}
