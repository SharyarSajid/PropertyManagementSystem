using Microsoft.EntityFrameworkCore;
using PropertyManagementSystem.Models;

namespace PropertyManagementSystem.Data
{

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }


        public DbSet<Signup> Signup { get; set; }
        public DbSet<Property> Property { get; set; }
        public DbSet<Payment> Payment { get; set; }
    }

    

}
