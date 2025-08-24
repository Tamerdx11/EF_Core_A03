using EF_Core_A03.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_A03.Context;

internal class CompanyContext : DbContext
{
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLazyLoadingProxies()
            .UseSqlServer("server = .; database = Company; trusted_connection = true; TrustServerCertificate = true");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        /// ---- TPH Mapping ----
        //modelBuilder.Entity<PartTimeEmployee>()
        //    .HasBaseType<Employee>()
        //    .HasDiscriminator<string>("EmployeeType")
        //    .HasValue<PartTimeEmployee>("PTE");

        //modelBuilder.Entity<FullTimeEmployee>()
        //    .HasBaseType<Employee>()
        //    .HasDiscriminator<string>("EmployeeType")
        //    .HasValue<FullTimeEmployee>("FTE");
        /// ---------------------


        /// ---- TPT Mapping ----
        //modelBuilder.Entity<Employee>()
        //    .ToTable("Employees");

        //modelBuilder.Entity<PartTimeEmployee>()
        //    .ToTable("PartTimeEmployees");

        //modelBuilder.Entity<FullTimeEmployee>()
        //    .ToTable("FullTimeEmployees");
        /// ---------------------


        /// ---- TPCC Mapping ----
        //modelBuilder.Entity<PartTimeEmployee>()
        //    .ToTable("PartTimeEmployees");

        //modelBuilder.Entity<FullTimeEmployee>()
        //    .ToTable("FullTimeEmployees");
        /// ---------------------


    }
}
