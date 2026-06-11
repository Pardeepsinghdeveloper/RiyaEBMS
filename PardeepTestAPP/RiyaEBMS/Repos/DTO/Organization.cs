using System;
using System.ComponentModel.DataAnnotations;

namespace RiyaEBMS.Repos.Organization.Models
{
    public class Organization
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

