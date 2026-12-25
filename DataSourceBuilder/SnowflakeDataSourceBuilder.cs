using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gears.Data.Snowflake;

/// <summary>
/// Creates, deletes and migrates the Snowflake database behind a data source.
/// </summary>
/// <typeparam name="TData">The Snowflake data source type.</typeparam>
[DataSourceProvider(DataSourceProvider.Snowflake)]
public class SnowflakeDataSourceBuilder<TData> : EFCoreDataSourceBuilder<TData>
    where TData : DbContext, IDatabaseSource
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SnowflakeDataSourceBuilder{TData}"/> class.
    /// </summary>
    /// <param name="logger">The logger used by the builder.</param>
    /// <param name="factory">The factory used to open data source instances.</param>
    public SnowflakeDataSourceBuilder(
        ILogger<SnowflakeDataSourceBuilder<TData>> logger,
        SnowflakeDataSourceFactory factory)
        : base(logger, factory)
    {
    }
}
