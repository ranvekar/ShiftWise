using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Models;

namespace ShiftWise.Api.Data;

public class ShiftWiseDbContext : DbContext
{
    public ShiftWiseDbContext(
        DbContextOptions<ShiftWiseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<ShiftAssignment> ShiftAssignments =>
        Set<ShiftAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>()
            .Property(employee => employee.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<ShiftAssignment>()
            .HasOne<Employee>()
            .WithMany()
            .HasForeignKey(assignment => assignment.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ShiftAssignment>()
            .HasOne<Shift>()
            .WithMany()
            .HasForeignKey(assignment => assignment.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ShiftAssignment>()
            .HasIndex(assignment => new
            {
                assignment.EmployeeId,
                assignment.ShiftId
            })
            .IsUnique();
    }
}