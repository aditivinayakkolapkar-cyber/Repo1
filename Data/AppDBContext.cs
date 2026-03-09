using Microsoft.EntityFrameworkCore;
using StudentAssignment.Models;

namespace StudentAssignment.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Student> Students {get; set;}
		public DbSet<Teachers> Teachers { get; set; }    


	}
}
