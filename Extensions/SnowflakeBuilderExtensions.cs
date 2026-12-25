using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gears.Data.Snowflake;

/// <summary>
/// Registration helpers for the Snowflake provider. Each overload registers the data source,
/// provider, factory and builder for a record interface.
/// </summary>
public static class SnowflakeBuilderExtensions
{
    /// <summary>Registers a Snowflake data source using settings configured in code.</summary>
    public static IServiceCollection UseSnowflakeDataSource<TInterface>(
        this IServiceCollection services,
        Action<DatabaseSettings> configureSettings,
        Action<DatabaseSettings, DbContextOptionsBuilder>? configureProvider = null)
        where TInterface : class, IRecord
        => services.UseSnowflakeDataSource(
            typeof(TInterface),
            DependenctInjectionExtentions.CreateSettings(configureSettings),
            configureProvider);

    /// <inheritdoc cref="UseSnowflakeDataSource{TInterface}(IServiceCollection, Action{DatabaseSettings}, Action{DatabaseSettings, DbContextOptionsBuilder}?)"/>
    public static IServiceCollection UseSnowflakeDataSource<TInterface>(
        this IServiceCollection services,
        Action<DatabaseSettings> configureSettings,
        Action<DbContextOptionsBuilder> configureOptions)
        where TInterface : class, IRecord
        => services.UseSnowflakeDataSource<TInterface>(
            configureSettings,
            DependenctInjectionExtentions.Adapt(configureOptions));

    /// <summary>Registers a Snowflake data source for a record interface resolved at runtime.</summary>
    public static IServiceCollection UseSnowflakeDataSource(
        this IServiceCollection services,
        Type interfaceType,
        Action<DatabaseSettings> configureSettings,
        Action<DatabaseSettings, DbContextOptionsBuilder>? configureProvider = null)
        => services.UseSnowflakeDataSource(
            interfaceType,
            DependenctInjectionExtentions.CreateSettings(configureSettings),
            configureProvider);

    /// <summary>Registers a Snowflake data source using existing settings.</summary>
    public static IServiceCollection UseSnowflakeDataSource<TInterface>(
        this IServiceCollection services,
        DatabaseSettings settings,
        Action<DatabaseSettings, DbContextOptionsBuilder>? configureProvider = null)
        where TInterface : class, IRecord
        => services.UseSnowflakeDataSource(typeof(TInterface), settings, configureProvider);

    /// <inheritdoc cref="UseSnowflakeDataSource{TInterface}(IServiceCollection, DatabaseSettings, Action{DatabaseSettings, DbContextOptionsBuilder}?)"/>
    public static IServiceCollection UseSnowflakeDataSource<TInterface>(
        this IServiceCollection services,
        DatabaseSettings settings,
        Action<DbContextOptionsBuilder> configureOptions)
        where TInterface : class, IRecord
        => services.UseSnowflakeDataSource(
            typeof(TInterface),
            settings,
            DependenctInjectionExtentions.Adapt(configureOptions));

    /// <summary>Registers a Snowflake data source for a record interface resolved at runtime.</summary>
    public static IServiceCollection UseSnowflakeDataSource(
        this IServiceCollection services,
        Type interfaceType,
        DatabaseSettings settings,
        Action<DatabaseSettings, DbContextOptionsBuilder>? configureProvider = null)
        => services.AddDataSource<SnowflakeDataSourceOptions, DbContextOptionsBuilder>(
            interfaceType,
            DataSourceProvider.Snowflake,
            settings,
            ApplyDefaults,
            configureProvider);

    /// <summary>Registers a named Snowflake data source from configuration.</summary>
    public static IServiceCollection UseSnowflakeDataSource<TInterface>(
        this IServiceCollection services,
        IConfiguration configuration,
        string name,
        Action<DatabaseSettings, DbContextOptionsBuilder>? configureProvider = null)
        where TInterface : class, IRecord
        => services.UseSnowflakeDataSource(
            typeof(TInterface),
            DependenctInjectionExtentions.ReadSettings(configuration, name),
            configureProvider);

    /// <inheritdoc cref="UseSnowflakeDataSource{TInterface}(IServiceCollection, IConfiguration, string, Action{DatabaseSettings, DbContextOptionsBuilder}?)"/>
    public static IServiceCollection UseSnowflakeDataSource<TInterface>(
        this IServiceCollection services,
        IConfiguration configuration,
        string name,
        Action<DbContextOptionsBuilder> configureOptions)
        where TInterface : class, IRecord
        => services.UseSnowflakeDataSource<TInterface>(
            configuration,
            name,
            DependenctInjectionExtentions.Adapt(configureOptions));

    /// <summary>Registers a named Snowflake data source for a runtime record interface.</summary>
    public static IServiceCollection UseSnowflakeDataSource(
        this IServiceCollection services,
        Type interfaceType,
        IConfiguration configuration,
        string name,
        Action<DatabaseSettings, DbContextOptionsBuilder>? configureProvider = null)
        => services.UseSnowflakeDataSource(
            interfaceType,
            DependenctInjectionExtentions.ReadSettings(configuration, name),
            configureProvider);

    /// <summary>
    /// Applies Snowflake's connection string, command timeout, maximum batch size and optional
    /// migrations assembly to EF Core options.
    /// </summary>
    public static void ApplyDefaults(DatabaseSettings settings, DbContextOptionsBuilder options)
    {
        options.UseSnowflake(settings.ConnectionString, snowflake =>
        {
            snowflake.CommandTimeout(settings.ExecutionTimeout);
            snowflake.MaxBatchSize(settings.MaxBatchSize);
            if (!string.IsNullOrWhiteSpace(settings.Migrations.Assembly))
                snowflake.MigrationsAssembly(settings.Migrations.Assembly);
        });
    }
}
