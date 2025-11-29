using Microsoft.EntityFrameworkCore;

namespace Employee_Mnagment_System
{
    public class EmployeeContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
                optionsBuilder.UseSqlServer(
                  "Data Source=DESKTOP-SFA0M5P\\SQLEXPRESS;Initial Catalog=EmployeeDB;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=True"
                );
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .HasKey(e => e.EmpId);
        }

    }
}
