# Gears.Data.Snowflake

Snowflake provider for Gears.Framework, implemented through the third-party
`EFCore.Snowflake` Entity Framework Core provider and the official `Snowflake.Data`
connector.

## Usage

Derive a data source and provider for your record interface:

```csharp
public sealed class CustomerDb : SnowflakeDataSource<CustomerDb, ICustomerRecord>
{
    public CustomerDb(
        DatabaseSettings settings,
        DbContextOptions options,
        ILogger logger)
        : base(settings, options, logger)
    {
    }
}

public sealed class CustomerProvider
    : SnowflakeDataSourceProvider<CustomerDb, ICustomerRecord>
{
    public CustomerProvider(
        ILogger<CustomerProvider> logger,
        SnowflakeDataSourceFactory factory)
        : base(logger, factory)
    {
    }
}
```

Register the record interface:

```csharp
services.UseSnowflakeDataSource<ICustomerRecord>(settings =>
{
    settings.UseConnection(
        "account=...;user=...;authenticator=...;db=SHOP;schema=PUBLIC;warehouse=APP");
});

// Or from TernaryData:DataSources:Customers:
services.UseSnowflakeDataSource<ICustomerRecord>(configuration, "Customers");
```

The connection string is passed to the Snowflake connector unchanged. Password,
key-pair/JWT, OAuth and workload-identity configuration therefore follows the
connector's supported connection properties. Do not commit credentials.

`UseSnowflake` is applied with `ExecutionTimeout`, `MaxBatchSize` and the optional
migrations assembly. A final provider options action can add logging, interceptors,
or other EF Core configuration.

## Mapping and behavior

- Gears.Framework-owned `Key` values use `BINARY(12)` and the normal
  `KeyValueGenerator`.
- `Version` is stored as JSON text through the shared converter.
- `TimeStamp` uses `NUMBER(38,0)` as an application-incremented EF concurrency
  token. Real-account concurrency is covered by the opt-in test suite.
- Tables default to the `PUBLIC` schema. Explicit `[DbTable]` schema names take
  precedence, followed by `DatabaseSettings.Schema`.
- Derived Snowflake object names follow `NamingSettings`; explicit attribute names
  are preserved.
- Unquoted Snowflake identifiers are normalized by Snowflake, while EF quotes
  generated identifiers. Existing mixed-case objects should use explicit mapping
  names.
- `DateTime` columns are `TIMESTAMP_NTZ` (EF's mapping): values are stored as given, with no
  time zone. Store UTC, as `Version` and `DateTime.UtcNow` defaults do.
- The query model's `Snowflake` dialect writes `:p0` parameters (the connector binds `:name`
  and `?`, not `@name`), `LIMIT … OFFSET` paging and `TO_BINARY('…', 'HEX')` keys in display text.
- Primitive collections, owned types and relationships are modeled through the
  upstream EF provider and remain subject to its Snowflake type/DDL support.
- Builders use the shared EF Core builder and migration services.

Snowflake permanent tables do not implement ordinary relational indexes. Declared
`[DbIndex]` attributes are logged (one warning per index, with its name or `(unnamed)`) and
ignored, and `DataSourceProvider.Snowflake.SupportsIndexes()` is false, so unique, filtered and descending
index semantics are not provided. Use an explicit application strategy or a
separate Hybrid Tables implementation when enforced uniqueness is required.

The initial provider has no `IFileStore`. `OpenFileStore()` throws
`NotSupportedException`, file/catalog suites are not registered, and file
properties on Snowflake records are not linked automatically.

## Privileges

For a new database, the configured role needs permission to create and drop the
database and its schemas, tables, sequences and migration history. For an existing
database, grant the DML and DDL permissions required by the selected operations.
`DatabaseSettings.UseExistingDatabase(...)` protects destructive drops.

## Tests

Set `TERNARY_SNOWFLAKE` to a connector-compatible connection string to enable the
real-account shared suites. The role needs database-creation privileges; each test
host creates and drops a uniquely named database. Without the secret, those tests
skip cleanly and model/script tests still run.

```bash
dotnet test tests/Gears.Data.Snowflake.Tests --filter "Category!=Performance"
```

Performance tests are opt-in and execute only with `Category=Performance`.
Snowflake connection secrets must not be placed in source, snapshots or test
output.

## Dependency notice

`EFCore.Snowflake` 10.0.15 is a third-party, LGPL-3.0-only EF Core provider. It is
not a Snowflake-supported provider. The transitive `Snowflake.Data` connector is
Apache-2.0 licensed. Review `THIRD-PARTY-NOTICES.md` and complete the project's
distribution/license review before publishing.

## Part of Gears.Framework

This library is one piece of
[Gears.Framework](https://github.com/TernaryTech-io/Gears.Framework), a framework that
provides common CRUD, provider, builder and query surfaces across databases and
files.

## License

The Gears.Framework Snowflake adapter is licensed under the MPL-2.0 in `LICENSE`.
Dependencies retain their own licenses.
