using EncurtadorDeURL.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace EncurtadorDeURL.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<EncurtadorModel> Encurtadores { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Define o arquivo SQLite local            
            optionsBuilder.UseSqlite("Data Source=app.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EncurtadorModel>().Property(p => p.Id).ValueGeneratedOnAdd();
        }
    }
}