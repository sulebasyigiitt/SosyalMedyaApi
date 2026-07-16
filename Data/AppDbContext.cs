using Microsoft.EntityFrameworkCore;
using SosyalMedyaApi.Models;

namespace SosyalMedyaApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Gonderi> Gonderiler { get; set; }

    }
}
