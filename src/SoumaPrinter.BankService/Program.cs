using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SoumaPrinter;
using Volo.Abp.Modularity;
if (args is ["--architecture"])
{
    Console.WriteLine(System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture);
    return;
}
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(o => o.ServiceName = "SoumaPrinter.BankService");
var app = await builder.Services.AddApplicationAsync<WorkerModule>();
using var host = builder.Build();
await app.InitializeAsync(host.Services);
try { await host.RunAsync(); } finally { await app.ShutdownAsync(); }
[DependsOn(typeof(SoumaDataModule), typeof(SoumaApplicationModule))]
public class WorkerModule : AbpModule { }

