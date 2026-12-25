using EFCore.Snowflake.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;

namespace Gears.Data.Snowflake;

/// <summary>
/// The base for Snowflake data sources. Gears.Data-owned keys are stored as
/// <c>BINARY(12)</c>; the concurrency token is a numeric value; and indexes are ignored on
/// Snowflake permanent tables because the upstream provider cannot emit enforceable indexes.
/// </summary>
/// <typeparam name="TData">The concrete data source type deriving from this class.</typeparam>
/// <typeparam name="TRecord">The record interface (or base type) served by this data source.</typeparam>
[DataSourceProvider(DataSourceProvider.Snowflake)]
public abstract class SnowflakeDataSource<TData, TRecord>
    : EFCoreDataSource<TData, TRecord, Key>, IDatabaseSource, IDataSource
    where TRecord : IRecord
    where TData : DbContext, IDatabaseSource<TRecord, Key>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SnowflakeDataSource{TData, TRecord}"/> class.
    /// </summary>
    /// <param name="settings">The database settings.</param>
    /// <param name="options">The EF Core context options.</param>
    /// <param name="logger">The logger used by the data source.</param>
    public SnowflakeDataSource(DatabaseSettings settings, DbContextOptions options, ILogger logger)
        : base(settings, options, logger)
    {
    }

    /// <summary>
    /// Configures the upstream provider to ignore indexes before building the Gears.Data model.
    /// </summary>
    /// <inheritdoc/>
    protected override void AutoBuildModel(ModelBuilder builder)
    {
        builder.SetIndexBehavior(SnowflakeIndexBehavior.Ignore);
        base.AutoBuildModel(builder);
    }

    /// <summary>
    /// Configures <c>Id</c> as a generated <c>BINARY(12)</c> key.
    /// </summary>
    /// <inheritdoc/>
    protected override EntityTypeBuilder ConfigureKey(EntityTypeBuilder builder)
    {
        builder.HasKey("Id");
        builder.Property("Id")
            .HasColumnType("BINARY(12)")
            .HasConversion(new KeyByteConverter().ToValueConverter())
            .HasValueGenerator<KeyValueGenerator>()
            .ValueGeneratedOnAdd();
        return builder;
    }

    /// <summary>
    /// Logs each declared index without adding it to the EF model: Snowflake permanent tables do
    /// not enforce ordinary relational indexes.
    /// </summary>
    /// <inheritdoc/>
    protected override EntityTypeBuilder BuildIndexes(EntityTypeBuilder _this, Type type)
    {
        if (!IsValidType(type))
            return _this;

        var properties = type.GetProperties()
            .Select(p => (Property: p, Attribute: p.GetCustomAttribute<DbIndexAttribute>()))
            .Where(p => p.Attribute is not null)
            .ToList();

        foreach (var p in properties.Where(p => p.Attribute!.GroupId < 0))
            LogIgnoredIndex(_this, type, [p.Property], p.Attribute!);
        foreach (var group in properties.Where(p => p.Attribute!.GroupId >= 0).GroupBy(p => p.Attribute!.GroupId))
            LogIgnoredIndex(_this, type, group.Select(p => p.Property), group.First().Attribute!);

        return _this;
    }

    /// <summary>Snowflake indexes are not represented by this provider.</summary>
    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">Always; callers must use <see cref="BuildIndexes"/>.</exception>
    protected override IndexBuilder BuildIndex(EntityTypeBuilder _this, IGrouping<long, PropertyInfo> group)
        => throw new NotSupportedException("Snowflake permanent tables do not support Gears.Data DbIndex attributes.");

    /// <summary>
    /// Maps <see cref="Key"/> values to <c>BINARY(12)</c>, and the <c>TimeStamp</c> concurrency
    /// token to <c>NUMBER(38,0)</c>.
    /// </summary>
    /// <inheritdoc/>
    protected override PropertyBuilder BuildProperty(EntityTypeBuilder _this, PropertyInfo property)
    {
        var builder = base.BuildProperty(_this, property);
        if (property.PropertyType == typeof(Key))
            builder.HasColumnType("BINARY(12)")
                .HasConversion(new KeyByteConverter().ToValueConverter());
        if (property.VersionAttribute() is not null)
            builder.HasColumnType("NUMBER(38,0)")
                .HasConversion(new ValueConverter<object, long>(
                    value => Convert.ToInt64(value, CultureInfo.InvariantCulture),
                    value => value))
                .IsConcurrencyToken()
                .ValueGeneratedNever();
        return builder;
    }

    /// <summary>
    /// Initializes and increments the numeric Snowflake concurrency token on owned records.
    /// </summary>
    /// <inheritdoc/>
    protected override void UpdateTimestamps()
    {
        base.UpdateTimestamps();
        foreach (var entry in ChangeTracker.Entries<IRecord>())
        {
            if (entry.Entity is ExternalRecord)
                continue;
            if (entry.State == EntityState.Added)
                entry.Entity.TimeStamp = 1L;
            else if (entry.State == EntityState.Modified)
                entry.Entity.TimeStamp = Convert.ToInt64(entry.Entity.TimeStamp ?? 0L, CultureInfo.InvariantCulture) + 1;
        }
    }

    private void LogIgnoredIndex(EntityTypeBuilder builder, Type type, IEnumerable<PropertyInfo> properties, DbIndexAttribute index)
    {
        var columns = string.Join(", ", properties.Select(p => p.Name));
        Logger.LogWarning(
            "{Entity}: ignored DbIndex {Index} on ({Columns}); Snowflake permanent tables do not support relational indexes.",
            type.Name, string.IsNullOrEmpty(index.Name) ? "(unnamed)" : index.Name, columns);
    }
}
