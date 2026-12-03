using System;

namespace ScheduleSync.Infrastructure.Persistence
{
    public sealed class StopDatabaseBusyException : Exception
    {
        public StopDatabaseBusyException()
            : base("Another stop-list synchronization is already in progress.")
        {
        }
    }
}
