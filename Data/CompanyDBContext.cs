using Microsoft.EntityFrameworkCore;
using EmployeeExercise_EF.Models;

public class CompanyDBContext : DbContext
{
    public CompanyDBContext(DbContextOptions<CompanyDBContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees  { get; set; }
}
