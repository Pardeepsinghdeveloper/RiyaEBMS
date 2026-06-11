using Microsoft.EntityFrameworkCore;
using HotelStaffService.Domain.Entities;
using System;

namespace HotelStaffService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<StaffMember> StaffMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StaffMember>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => x.EmployeeCode).IsUnique();
                b.Property(x => x.EmployeeCode).IsRequired();
                b.Property(x => x.FirstName).IsRequired();
            });

            // Seed sample data
            var id1 = Guid.NewGuid();
            var id2 = Guid.NewGuid();
            modelBuilder.Entity<StaffMember>().HasData(
                new StaffMember
                {
                    Id = id1,
                    EmployeeCode = "EMP001",
                    FirstName = "Alice",
                    LastName = "Johnson",
                    Email = "alice@example.com",
                    PhoneNumber = "+1234567890",
                    Department = "FrontDesk",
                    Designation = "Receptionist",
                    Salary = 3500m,
                    JoiningDate = DateTime.UtcNow.AddYears(-1),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new StaffMember
                {
                    Id = id2,
                    EmployeeCode = "EMP002",
                    FirstName = "Bob",
                    LastName = "Smith",
                    Email = "bob@example.com",
                    PhoneNumber = "+1987654321",
                    Department = "Housekeeping",
                    Designation = "Supervisor",
                    Salary = 4200m,
                    JoiningDate = DateTime.UtcNow.AddYears(-2),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsDeleted = false
                }
            );
        }
    }
}