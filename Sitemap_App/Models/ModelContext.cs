using Microsoft.EntityFrameworkCore;

public class ModelContext : DbContext
    {
    public DbSet<Articles> Articles { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=;Initial Catalog=;Persist Security Info=True;User ID=;Password=;Encrypt=False;");
        }
        public ModelContext()
        {
            Database.EnsureCreated();
        }
    }
