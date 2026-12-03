namespace ScheduleSync.Infrastructure.Persistence
{
    public sealed class StopSyncResult
    {
        public int ReceivedCount { get; set; }

        public int AddedCount { get; set; }

        public int UpdatedCount { get; set; }

        public int ReactivatedCount { get; set; }

        public int DeactivatedCount { get; set; }

        public bool Saved { get; set; }

        public bool EmptySnapshot { get; set; }
    }
}
