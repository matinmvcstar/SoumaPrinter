using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SoumaPrinter;
var builder=Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(o=>o.ServiceName="SoumaPrinter.BankService");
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
  
  while(!token.IsCancellationRequested)
  {
   await db.Import();
   await Task.Delay(500,token);
  }
 }
}

