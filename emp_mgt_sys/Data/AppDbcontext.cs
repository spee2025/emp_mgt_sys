using emp_mgt_sys.Models;
using Microsoft.EntityFrameworkCore;

namespace emp_mgt_sys.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Employee> Employees => Set<Employee>();
    }
}
