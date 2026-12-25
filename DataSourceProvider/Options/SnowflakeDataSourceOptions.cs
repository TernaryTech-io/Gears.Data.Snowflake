using Microsoft.EntityFrameworkCore;

namespace Gears.Data.Snowflake;

/// <summary>
/// Snowflake provider options: database settings plus the action that configures a
/// <see cref="DbContextOptionsBuilder"/>.
/// </summary>
public class SnowflakeDataSourceOptions : EntityFrameworkProviderOptions<DbContextOptionsBuilder>
{
}
