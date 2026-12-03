using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScheduleSync.Infrastructure.Persistence
{
    [Table("TarifZones")]
    public sealed class TarifZone
    {
        public TarifZone()
        {
            StopGroups = new HashSet<StopGroup>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InternalId { get; set; }

        [Required]
        [MaxLength(50)]
        public string TarifZoneName { get; set; }

        [Required]
        [MaxLength(4)]
        public string Status { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ICollection<StopGroup> StopGroups { get; set; }
    }
}
