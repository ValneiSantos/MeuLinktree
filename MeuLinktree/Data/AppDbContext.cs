using Microsoft.EntityFrameworkCore;
using MeuLinktree.Models;
namespace MeuLinktree.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<LinkItem> Links { get; set; }
    }
}
