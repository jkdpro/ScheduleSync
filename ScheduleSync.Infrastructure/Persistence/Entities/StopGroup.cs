using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScheduleSync.Infrastructure.Persistence
{
    [Table("StopGroups")]
    public sealed class StopGroup
    {
        public StopGroup()
        {
            Stops = new HashSet<Stop>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InternalId { get; set; }

        [Required]
        [MaxLength(100)]
        public string StopGroupName { get; set; }

        public int TarifZoneInternalId { get; set; }

        [Required]
        [MaxLength(4)]
        public string Status { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("TarifZoneInternalId")]
        public TarifZone TarifZone { get; set; }

        public ICollection<Stop> Stops { get; set; }
    }
}
