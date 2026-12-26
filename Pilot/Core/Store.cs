using Microsoft.EntityFrameworkCore;
using System.Globalization;
namespace SoumaPrinter;
public sealed class Store:DbContext
{
 protected override void OnConfiguring(DbContextOptionsBuilder b) =>
  b.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=SoumaPrinterPilot;Integrated Security=true;TrustServerCertificate=true");
 public async Task<int> Tick(int printer,Guid boot,bool init,int finish)
 {
  var t=DateTime.Now;
  var c=new PersianCalendar();
  var day=FormattableString.Invariant($"{c.GetYear(t):0000}{c.GetMonth(t):00}{c.GetDayOfMonth(t):00}");
  var clock=t.ToString("HHmmss",CultureInfo.InvariantCulture);
  return (await Database.SqlQuery<int>($"EXEC dbo.Tick {printer},{boot},{init},{day},{clock},{finish}").ToListAsync()).Single();
 }
 public Task Send(int id,bool run)=>Database.ExecuteSqlAsync($"INSERT Commands(PrinterId,Run) SELECT Id,{run} FROM Printers WHERE Id={id} OR {id}=0");
 public Task Sample()=>Database.ExecuteSqlRawAsync("INSERT Incoming DEFAULT VALUES");
 public Task Import()=>Database.ExecuteSqlRawAsync("EXEC dbo.ImportDemo");
 public Task<List<Device>> Devices()=>Database.SqlQueryRaw<Device>("SELECT Id,Running,CAST(IIF(Beat>DATEADD(second,-5,SYSUTCDATETIME()),1,0) AS bit) Online FROM Printers ORDER BY Id").ToListAsync();
 public Task<List<Job>> Jobs()=>Database.SqlQueryRaw<Job>("SELECT Id,Status,PrinterId,StartTime,EndTime FROM PrintOrders ORDER BY Id DESC").ToListAsync();
}
public record Device(int Id,bool Running,bool Online);
public record Job(int Id,int Status,int? PrinterId,string? StartTime,string? EndTime);

