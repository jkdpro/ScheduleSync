using System;

namespace ScheduleSync.Infrastructure.Persistence
{
    public sealed class StopGridItem
    {
        public int StopId { get; set; }

        public string StopCode { get; set; }

        public string StopName { get; set; }

        public double? StopLatitude { get; set; }

        public double? StopLongitude { get; set; }

        public string StopGroupName { get; set; }

        public string TarifZoneName { get; set; }

        public string Status { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
