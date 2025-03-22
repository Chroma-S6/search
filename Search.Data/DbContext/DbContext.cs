using Common;
using Search.Data.Dbo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Search.Data.DbContext;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IOptions<PostgresOptions> settings)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<SearchDbo> Searchs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SearchDbo>(builder =>
        {
            builder.HasKey(e => e.Id);
        });
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(
                $"Host={settings.Value.Host};Port={settings.Value.Port};Database={settings.Value.DatabaseName};Username={settings.Value.Username};Password={settings.Value.Password};");
    }
}