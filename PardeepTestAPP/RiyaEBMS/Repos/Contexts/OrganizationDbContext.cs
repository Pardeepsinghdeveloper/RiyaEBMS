using Microsoft.EntityFrameworkCore;
using RiyaEBMS.Repos.Organization.Models;

namespace RiyaEBMS.Repos.Contexts
{
    public class OrganizationDbContext : DbContext
    {
        public OrganizationDbContext(DbContextOptions<OrganizationDbContext> options) : base(options)
        {
        }

        public DbSet<RiyaEBMS.Repos.Organization.Models.Organization> Organizations { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RiyaEBMS.Repos.Organization.Models.Organization>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            });
        }
    }
}

