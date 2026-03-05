using CRUDE_Project.Model;
using Microsoft.EntityFrameworkCore;

namespace CRUDE_Project.DB
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Division> Division { get; set; }
        public DbSet<District> District { get; set; }
    }
}
