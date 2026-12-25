using Microsoft.Extensions.Logging;

namespace Gears.Data.Snowflake;

/// <summary>
/// The base data source provider for Snowflake data sources.
/// </summary>
/// <typeparam name="TData">The Snowflake data source type operations are delegated to.</typeparam>
/// <typeparam name="TRecord">The record interface (or base type) served by this provider.</typeparam>
[DataSourceProvider(DataSourceProvider.Snowflake)]
public abstract class SnowflakeDataSourceProvider<TData, TRecord>
    : DataSourceProvider<TData, TRecord, Key>
    where TRecord : IRecord
    where TData : class, IDatabaseSource<TRecord, Key>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SnowflakeDataSourceProvider{TData, TRecord}"/> class.
    /// </summary>
    /// <param name="logger">The logger used by the provider.</param>
    /// <param name="factory">The factory used to open data source instances.</param>
    public SnowflakeDataSourceProvider(ILogger logger, SnowflakeDataSourceFactory factory)
        : base(logger, factory)
    {
    }

    /// <summary>Not supported: the Snowflake provider has no file store.</summary>
    /// <exception cref="NotSupportedException">Always.</exception>
    public override IFileStore OpenFileStore()
        => throw new NotSupportedException("The Snowflake provider has no file store.");
}
