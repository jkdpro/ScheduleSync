using System;

namespace ScheduleSync.Infrastructure.Persistence
{
    public sealed class StopSnapshotValidationException : Exception
    {
        public StopSnapshotValidationException(string message)
            : base(message)
        {
        }
    }
}
