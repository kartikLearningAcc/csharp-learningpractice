using System; // Provides core .NET types such as IDisposable.
using Microsoft.EntityFrameworkCore; // Provides DbContext, DbContext.Database.Migrate(), and UseSeeding.
using Microsoft.Extensions.DependencyInjection; // Provides CreateScope() and GetRequiredService<T>().

namespace GamesStore.Api; // Groups extension methods under the GamesStore.Api namespace.

/// <summary>
/// Provides extension methods for registering and migrating the GameStore database context.
/// </summary>
public static class DataExtensions
{
    /// <summary>
    /// Creates a service scope, resolves <see cref="GameStoreContext"/>, and applies pending migrations.
    /// </summary>
    /// <param name="app">The configured <see cref="WebApplication"/> instance.</param>
    public static void MigrateDb(this WebApplication app)
    {
        // Create a scoped provider so scoped services like GameStoreContext resolve and dispose cleanly.
        using var scope = app.Services.CreateScope();

        // Resolve GameStoreContext from the DI container (throws InvalidOperationException if unregistered).
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();

        // Create the database if missing and apply any unapplied migrations.
        dbContext.Database.Migrate();
    }

    /// <summary>
    /// Registers <see cref="GameStoreContext"/> with SQLite and initial <see cref="Genre"/> seed data.
    /// </summary>
    /// <param name="builder">The <see cref="WebApplicationBuilder"/> used to configure services.</param>
    public static void AddGamesStoreDb(this WebApplicationBuilder builder)
    {
        // Read ConnectionStrings:GameStore (or ConnectionStrings__GameStore env var), with a local default.
        var connString = builder.Configuration.GetConnectionString("GameStore")
            ?? "Data Source=GameStore.db";

        // Register GameStoreContext with SQLite and idempotent seeding on startup/migration.
        builder.Services.AddScoped<GameStoreContext>();
        builder.Services.AddSqlite<GameStoreContext>(
            connString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "Fighting" },
                        new Genre { Name = "RPG" },
                        new Genre { Name = "Platform" },
                        new Genre { Name = "Racing" },
                        new Genre { Name = "Sports" }
                    );
                    context.SaveChanges();
                }
            })
        );
    }
}               