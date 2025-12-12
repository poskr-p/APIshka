using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    public class UsersDBContext : DbContext
    {
        public UsersDBContext(DbContextOptions options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

    }
}
