using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RiyaEBMS.Repos.Office.Models
{
    [Table("office", Schema = "ebm_core")]
    public class Office
    {
        [Key]
        [Column("office_id")]
        public long OfficeId { get; set; }

        [Column("entity_id")]
        public long EntityId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("office_code")]
        public string OfficeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("office_name")]
        public string OfficeName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("office_short_name")]
        public string OfficeShortName { get; set; } = string.Empty;

        [StringLength(1000)]
        [Column("description")]
        public string? Description { get; set; }

        [Column("status_id")]
        public int StatusId { get; set; }

        [Column("created_by")]
        public long CreatedBy { get; set; }

        [Column("created_on")]
        public DateTime CreatedOn { get; set; }

        [Column("modified_by")]
        public long? ModifiedBy { get; set; }

        [Column("modified_on")]
        public DateTime? ModifiedOn { get; set; }

        [Column("approved_by")]
        public long? ApprovedBy { get; set; }

        [Column("approved_on")]
        public DateTime? ApprovedOn { get; set; }
    }
}
