using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScheduleSync.Infrastructure.Persistence
{
    // TODO: add attributes for validation of mapped properties

    [Table("Stops")]
    public sealed class Stop
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int StopId { get; set; }

        [MaxLength(20)]
        public string StopCode { get; set; }

        [Required]
        [MaxLength(100)]
        public string StopName { get; set; }

        // TODO: consider changing to dedicated type for coordinates
        public double? StopLatitude { get; set; }

        public double? StopLongitude { get; set; }

        public int StopGroupId { get; set; }

        [Required]
        [MaxLength(4)]
        public string Status { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("StopGroupId")]
        public StopGroup StopGroup { get; set; }
    }
}
