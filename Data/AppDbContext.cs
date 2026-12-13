using EmployeeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}

// DbContext	Base class provided by EF Core
// AppDbContext	Our own DbContext class
// DbContextOptions	Provides database configuration
// DbSet<Employee>	Represents the Employee entity collection
// Employees	Represents the table mapping