using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SoumaPrinter;
var builder=Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(o=>o.ServiceName="SoumaPrinter.Service");
builder.Services.AddHostedService<Worker>();
await builder.Build().RunAsync();

sealed class Worker:BackgroundService
{
 protected override async Task ExecuteAsync(CancellationToken token)
 {
  while(!token.IsCancellationRequested)
  {
   try { await RunSession(token); }
   catch(Microsoft.Data.SqlClient.SqlException ex) when(ex.Number!=51000)
   {
    Console.Error.WriteLine($"SQL error {ex.Number}. Retrying session in five seconds.");
    await Task.Delay(5000,token);
   }
  }
 }
 static async Task RunSession(CancellationToken token)
 {
  await using var db=new Store();
  // Two virtual printers in the pilot. Physical drivers are deliberately absent.
  var boot=Guid.NewGuid();
  int[] active=new int[3];
  long[] due=new long[3];
  for(int p=1;p<=2;p++) await db.Tick(p,boot,true,0);
  while(!token.IsCancellationRequested)
  {
   for(int p=1;p<=2;p++)
   {
    int finish=Environment.TickCount64>=due[p]?active[p]:0;
    int next=await db.Tick(p,boot,false,finish);
    if(finish>0) active[p]=0;
    if(next>0){active[p]=next;due[p]=Environment.TickCount64+6000;}
   }
   await Task.Delay(500,token);
  }
 }
}

