using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("data source=LAPTOP-FAOLKJJ4;database=EfCoreCodeFirstDB;integrated security=true;trustservercertificate=true;");
    }
}
