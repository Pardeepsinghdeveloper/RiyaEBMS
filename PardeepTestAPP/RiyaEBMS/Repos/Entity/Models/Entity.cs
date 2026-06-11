using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RiyaEBMS.Repos.Entity.Models
{
    [Table("entity", Schema = "ebm_core")]
    public sealed class Entity
    {
        [Key]
        [Column("entity_id")]
        public long EntityId { get; set; }

        [Column("organization_id")]
        public long OrganizationId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("entity_code")]
        public string EntityCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("entity_name")]
        public string EntityName { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("entity_short_name")]
        public string? EntityShortName { get; set; }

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

