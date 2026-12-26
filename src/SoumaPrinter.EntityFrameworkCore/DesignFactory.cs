using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace SoumaPrinter;

public class DesignFactory : IDesignTimeDbContextFactory<SoumaDbContext>
{
    public SoumaDbContext CreateDbContext(string[] args) =>
     new(new DbContextOptionsBuilder<SoumaDbContext>().UseSqlServer(SoumaDataModule.Local).Options);
}
