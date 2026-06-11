using Microsoft.EntityFrameworkCore;
using EntityModel = RiyaEBMS.Repos.Entity.Models.Entity;

namespace RiyaEBMS.Repos.Contexts
{
    public class EntityDbContext : DbContext
    {
        public EntityDbContext(DbContextOptions<EntityDbContext> options) : base(options)
        {
        }

        public DbSet<EntityModel> Entities { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EntityModel>(entity =>
            {
                entity.ToTable("entity", "ebm_core");
                entity.HasKey(x => x.EntityId);

                entity.Property(x => x.EntityId).HasColumnName("entity_id");
                entity.Property(x => x.OrganizationId).HasColumnName("organization_id");
                entity.Property(x => x.EntityCode)
                    .HasColumnName("entity_code")
                    .HasMaxLength(50)
                    .IsRequired();
                entity.Property(x => x.EntityName)
                    .HasColumnName("entity_name")
                    .HasMaxLength(200)
                    .IsRequired();
                entity.Property(x => x.EntityShortName)
                    .HasColumnName("entity_short_name")
                    .HasMaxLength(100);
                entity.Property(x => x.Description)
                    .HasColumnName("description")
                    .HasMaxLength(1000);
                entity.Property(x => x.StatusId).HasColumnName("status_id");
                entity.Property(x => x.CreatedBy).HasColumnName("created_by");
                entity.Property(x => x.CreatedOn).HasColumnName("created_on");
                entity.Property(x => x.ModifiedBy).HasColumnName("modified_by");
                entity.Property(x => x.ModifiedOn).HasColumnName("modified_on");
                entity.Property(x => x.ApprovedBy).HasColumnName("approved_by");
                entity.Property(x => x.ApprovedOn).HasColumnName("approved_on");
            });
        }
    }
}

