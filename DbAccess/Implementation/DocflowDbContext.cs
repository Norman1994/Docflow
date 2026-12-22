namespace DbAccess.Implementation;

using System.Reflection;
using Microsoft.EntityFrameworkCore;
using DbAccess.Entities;

public sealed class DocflowDbContext : DbContext
{
    public DbSet<DocumentEntity> Documents { get; set; } = null!;
    
    public DbSet<OutboxMessageEntity> OutboxMessages { get; set; } = null!;

    public DocflowDbContext(DbContextOptions<DocflowDbContext> options) : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}