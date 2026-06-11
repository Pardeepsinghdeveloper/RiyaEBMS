using Microsoft.EntityFrameworkCore;
using OfficeModel = RiyaEBMS.Repos.Office.Models.Office;

namespace RiyaEBMS.Repos.Contexts
{
    public class OfficeDbContext : DbContext
    {
        public OfficeDbContext(DbContextOptions<OfficeDbContext> options) : base(options)
        {
        }

        public DbSet<OfficeModel> Offices { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder){
    modelBuilder.Entity<OfficeModel>(entity =>
    {
        entity.ToTable("office", "ebm_core");

        entity.HasKey(x => x.OfficeId);

        entity.Property(x => x.OfficeId).HasColumnName("office_id");
        entity.Property(x => x.EntityId).HasColumnName("entity_id");

        entity.Property(x => x.OfficeCode)
            .HasColumnName("office_code")
            .HasMaxLength(50)
            .IsRequired();

        entity.Property(x => x.OfficeName)
            .HasColumnName("office_name")
            .HasMaxLength(200)
            .IsRequired();

        entity.Property(x => x.OfficeShortName)
            .HasColumnName("office_short_name")
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(x => x.Description)
            .HasColumnName("description");

        entity.Property(x => x.StatusId)
            .HasColumnName("status_id");

        entity.Property(x => x.CreatedBy)
            .HasColumnName("created_by");

        entity.Property(x => x.CreatedOn)
            .HasColumnName("created_on");

        entity.Property(x => x.ModifiedBy)
            .HasColumnName("modified_by");

        entity.Property(x => x.ModifiedOn)
            .HasColumnName("modified_on");

        entity.Property(x => x.ApprovedBy)
            .HasColumnName("approved_by");

        entity.Property(x => x.ApprovedOn)
            .HasColumnName("approved_on");
    });
}
    }
}

