using LabyZDotNeta5.Models;
using Microsoft.EntityFrameworkCore;

namespace LabyZDotNeta5.Data
{
    public class MoviesDbContext : DbContext
    {
        public DbSet<Movie> Movies { get; set; }
        public MoviesDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
