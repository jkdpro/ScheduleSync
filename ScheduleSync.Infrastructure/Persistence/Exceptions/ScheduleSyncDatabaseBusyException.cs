using System;

namespace ScheduleSync.Infrastructure.Persistence
{
    public sealed class ScheduleSyncDatabaseBusyException : Exception
    {
        public ScheduleSyncDatabaseBusyException()
            : base("Another stop-list synchronization is already in progress.")
        {
        }
    }
}
