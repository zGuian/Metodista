using ClientServer.MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientServer.MVC.DAO
{
    public class AppDbContext(DbContextOptions<AppDbContext> opts) : DbContext(opts)
    {
        public DbSet<Item> Items { get; set; } = null!;
    }
}
