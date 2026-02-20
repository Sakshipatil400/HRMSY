using System.Collections.Generic;
using System.Reflection.Emit;
using HRMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Data;

// IdentityDbContext gives us all Identity tables (AspNetUsers, AspNetRoles, etc.)
public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── DbSets (one per entity = one table) ──────────────────────────────
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Designation> Designations => Set<Designation>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Payroll> Payrolls => Set<Payroll>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // IMPORTANT: keeps Identity tables working

        // ── Employee ─────────────────────────────────────────────────────
        builder.Entity<Employee>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.EmployeeCode)
                .IsRequired()
                .HasMaxLength(20);

            e.HasIndex(x => x.EmployeeCode).IsUnique();

            e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(200);

            // Ignore computed property — EF can't store FullName (it's derived)
            e.Ignore(x => x.FullName);

            // Soft delete — global query filter (IsDeleted=false by default)
            e.HasQueryFilter(x => !x.IsDeleted);

            // Employee → Department (many employees in one department)
            e.HasOne(x => x.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict); // Don't delete dept if employees exist

            // Employee → Designation
            e.HasOne(x => x.Designation)
                .WithMany(d => d.Employees)
                .HasForeignKey(x => x.DesignationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Department ───────────────────────────────────────────────────
        builder.Entity<Department>(d =>
        {
            d.HasKey(x => x.Id);
            d.Property(x => x.Name).IsRequired().HasMaxLength(100);
            d.HasQueryFilter(x => !x.IsDeleted);

            // Self-referencing: Manager is an Employee
            d.HasOne(x => x.Manager)
                .WithMany()
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);
        });

        // ── Payroll ──────────────────────────────────────────────────────
        builder.Entity<Payroll>(p =>
        {
            p.HasKey(x => x.Id);

            // Decimal precision for money columns
            p.Property(x => x.BasicSalary).HasPrecision(18, 2);
            p.Property(x => x.HRA).HasPrecision(18, 2);
            p.Property(x => x.NetSalary).HasPrecision(18, 2);
            p.Property(x => x.TotalEarnings).HasPrecision(18, 2);
            p.Property(x => x.TotalDeductions).HasPrecision(18, 2);
            p.Property(x => x.ProvidentFund).HasPrecision(18, 2);
            p.Property(x => x.TaxDeducted).HasPrecision(18, 2);
            p.Property(x => x.ESI).HasPrecision(18, 2);
            p.Property(x => x.TravelAllowance).HasPrecision(18, 2);
            p.Property(x => x.OtherAllowances).HasPrecision(18, 2);
            p.Property(x => x.OtherDeductions).HasPrecision(18, 2);

            // One payroll per employee per month — unique constraint
            p.HasIndex(x => new { x.EmployeeId, x.Month, x.Year }).IsUnique();
        });

        // ── LeaveRequest ─────────────────────────────────────────────────
        builder.Entity<LeaveRequest>(l =>
        {
            l.HasKey(x => x.Id);
            l.Property(x => x.Reason).HasMaxLength(500);

            // TotalDays is computed in C# — ignore in DB
            l.Ignore(x => x.TotalDays);
        });

        // ── Attendance ───────────────────────────────────────────────────
        builder.Entity<Attendance>(a =>
        {
            a.HasKey(x => x.Id);

            // WorkingHours is computed in C# — ignore in DB
            a.Ignore(x => x.WorkingHours);

            // One attendance record per employee per day
            a.HasIndex(x => new { x.EmployeeId, x.Date }).IsUnique();
        });

        // ── Seed default Leave Types ──────────────────────────────────────
        builder.Entity<LeaveType>().HasData(
            new LeaveType { Id = 1, Name = "Annual Leave", MaxDaysPerYear = 18, IsPaid = true },
            new LeaveType { Id = 2, Name = "Sick Leave", MaxDaysPerYear = 12, IsPaid = true },
            new LeaveType { Id = 3, Name = "Casual Leave", MaxDaysPerYear = 6, IsPaid = true },
            new LeaveType { Id = 4, Name = "Unpaid Leave", MaxDaysPerYear = 30, IsPaid = false }
        );
    }
}

// Custom user — extends Identity's IdentityUser with our Employee link
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    // Optional link to Employee record
    public int? EmployeeId { get; set; }
}
