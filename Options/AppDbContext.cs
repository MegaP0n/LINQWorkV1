using Info;
using Microsoft.EntityFrameworkCore;

namespace Options
{
    public class AppDbContext : DbContext
    {
        public DbSet<Game> games { get; set; }

        public AppDbContext()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connString = @"Server=(localdb)\MSSQLLocalDB;Database=GameDb;Trusted_Connection=True;";
            optionsBuilder.UseSqlServer(connString);
        }
    }
}
