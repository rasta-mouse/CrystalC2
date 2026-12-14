using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Server.Listeners.Entities;
using Server.Artefacts.Entities;
using Server.Sessions.Entities;
using Server.Tasks.Entities;

namespace Server.Infrastructure;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<ListenerEntity> Listeners => Set<ListenerEntity>();
    public DbSet<ArtefactEntity> Artefacts => Set<ArtefactEntity>();
    public DbSet<SessionEntity> Sessions => Set<SessionEntity>();
    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();
    
    protected override void OnModelCreating(ModelBuilder builder)
        => builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    
    public override int SaveChanges()
        => SaveChangesAsync().GetAwaiter().GetResult();
}
