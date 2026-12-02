using System.Globalization;
using System.Runtime.Serialization;

namespace ScheduleSync.Infrastructure.Tristar.Models
{
    [DataContract(Name = "Stop")]
    public class TristarDtoStop
    {
        // The API returns coordinates as JSON strings, so they are kept as raw text and exposed as numbers.
        [DataMember(Name = "stopLat")]
        private string _stopLatitudeText;

        [DataMember(Name = "stopLon")]
        private string _stopLongitudeText;

        [DataMember(Name = "stopId")]
        public int StopId { get; set; }

        [DataMember(Name = "stopCode")]
        public string StopCode { get; set; }

        [DataMember(Name = "stopName")]
        public string StopName { get; set; }

        [DataMember(Name = "stopDesc")]
        public string StopDescription { get; set; }

        public double? StopLatitude
        {
            get { return ParseCoordinate(_stopLatitudeText); }
            set { _stopLatitudeText = FormatCoordinate(value); }
        }

        public double? StopLongitude
        {
            get { return ParseCoordinate(_stopLongitudeText); }
            set { _stopLongitudeText = FormatCoordinate(value); }
        }

        [DataMember(Name = "zoneId")]
        public string ZoneId { get; set; }

        [DataMember(Name = "stopURL")]
        public string StopUrl { get; set; }

        [DataMember(Name = "locationType")]
        public string LocationType { get; set; }

        [DataMember(Name = "parentStation")]
        public string ParentStation { get; set; }

        [DataMember(Name = "stopTimezone")]
        public string StopTimezone { get; set; }

        [DataMember(Name = "wheelchairBoarding")]
        public string WheelchairBoarding { get; set; }

        [DataMember(Name = "ticketZoneBorder")]
        public int? TicketZoneBorder { get; set; }

        [DataMember(Name = "onDemand")]
        public int? OnDemand { get; set; }

        private static double? ParseCoordinate(string text)
        {
            double value;
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }

            return null;
        }

        private static string FormatCoordinate(double? value)
        {
            return value.HasValue ? value.Value.ToString("R", CultureInfo.InvariantCulture) : null;
        }
    }
}
