using Microsoft.Extensions.Logging;

namespace Gears.Data.Snowflake;

/// <summary>
/// Creates Snowflake data sources.
/// </summary>
public class SnowflakeDataSourceFactory : EFCoreDataSourceFactory
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SnowflakeDataSourceFactory"/> class.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve dependencies.</param>
    /// <param name="options">The Snowflake provider options.</param>
    /// <param name="loggerFactory">The logger factory used to create loggers.</param>
    public SnowflakeDataSourceFactory(
        IServiceProvider serviceProvider,
        SnowflakeDataSourceOptions options,
        ILoggerFactory loggerFactory)
        : base(serviceProvider, options, loggerFactory)
    {
    }
}
