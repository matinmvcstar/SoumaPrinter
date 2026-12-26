using Microsoft.EntityFrameworkCore;
using SoumaPrinter;

if (args.Length != 0 && args is not ["--status"])
{
    Console.Error.WriteLine("Usage: SoumaPrinter.DbMigrator [--status]");
    return 2;
}

var connection = Environment.GetEnvironmentVariable("SOUMA_CONNECTION") ?? SoumaDataModule.Local;
try
{
    var options = new DbContextOptionsBuilder<SoumaDbContext>().UseSqlServer(connection).Options;
    await using var db = new SoumaDbContext(options);
    Console.WriteLine($"Database: {db.Database.GetDbConnection().Database}");
    var applied = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
    var pending = db.Database.GetMigrations().Except(applied).ToArray();
    Console.WriteLine($"Current: {applied.LastOrDefault() ?? "empty"}");
    Console.WriteLine($"Pending: {pending.Length}");
    if (args.Length != 0 || pending.Length == 0) return 0;

    await db.Database.MigrateAsync();
    var latest = (await db.Database.GetAppliedMigrationsAsync()).LastOrDefault();
    Console.WriteLine($"Updated: {latest}");
    return 0;
}
catch (Microsoft.Data.SqlClient.SqlException ex)
{
    Console.Error.WriteLine($"SQL error {ex.Number}. Check database access and migration permissions.");
    return 1;
}
