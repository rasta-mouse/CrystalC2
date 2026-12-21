using Mediator;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Server.Core;
using Server.Infrastructure;
using Server.Listeners.Commands;
using Server.Listeners.Services;
using Server.Artefacts.Services;
using Server.Sessions.Services;
using Server.Tasks.Services;

namespace Server;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddScoped<EventDispatchInterceptor>();
        builder.Services.AddScoped<DomainEventDispatcher>();
        builder.Services.AddScoped<C2Bridge>();
        builder.Services.AddSingleton<ListenerManager>();
        builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        builder.Services.AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>));
        builder.Services.AddSingleton(typeof(IBroker<>), typeof(Broker<>));
        builder.Services.AddMediator(o => o.ServiceLifetime = ServiceLifetime.Transient);
        
        builder.Services.AddDbContext<AppDbContext>((provider, options) =>
        {
            var csb = new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(AppContext.BaseDirectory, "data.db"),
                Mode = SqliteOpenMode.ReadWriteCreate,
                Cache = SqliteCacheMode.Shared
            };
      
            options.UseSqlite(csb.ConnectionString)
                .AddInterceptors(provider.GetRequiredService<EventDispatchInterceptor>());
        });

        builder.Services.AddHostedService<SessionHealthService>();
        builder.Services.AddGrpc();

        var app = builder.Build();
        
        await using var scope = app.Services.CreateAsyncScope();
        await using var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!await db.Database.EnsureCreatedAsync())
        {
            // start saved listeners
            var listeners = await db.Listeners.ToListAsync();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            foreach (var listener in listeners)
                await mediator.Send(new StartListenerCommand(listener));
        }
        
        app.MapGrpcService<ListenerService>();
        app.MapGrpcService<ArtefactService>();
        app.MapGrpcService<SessionService>();
        app.MapGrpcService<TaskService>();
        
        await app.RunAsync();
    }
}
