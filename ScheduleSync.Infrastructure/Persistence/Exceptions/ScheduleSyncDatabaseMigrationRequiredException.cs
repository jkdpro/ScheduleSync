using System;

namespace ScheduleSync.Infrastructure.Persistence
{
    public sealed class ScheduleSyncDatabaseMigrationRequiredException : InvalidOperationException
    {
        public ScheduleSyncDatabaseMigrationRequiredException()
            : base("The existing ScheduleSync database schema is incompatible with the required stop-list schema.")
        {
        }
    }
}
