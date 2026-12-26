using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SoumaPrinter;
using Volo.Abp.Modularity;
if (args is ["--architecture"])
{
    Console.WriteLine(System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture);
    return;
}
if (args is ["--probe-sdk", var folder])
{
    Environment.ExitCode = SdkProbe.Run(folder);
    return;
}
if (args is ["--verify-sdk"])
{
#if SOUMA_X86
    Environment.ExitCode = SdkProbe.Run(AppContext.BaseDirectory);
    if (Environment.ExitCode == 0) SoumaDevice.VerifyBindings();
#else
    Console.Error.WriteLine("The installed Souma SDK requires win-x86.");
    Environment.ExitCode = 5;
#endif
    return;
}
var builder = Host.CreateApplicationBuilder(args);
if (builder.Configuration["Souma:DataFolder"] is { Length: > 0 })
{
#if SOUMA_X86
    if (SdkProbe.Run(AppContext.BaseDirectory) != 0) throw new InvalidOperationException("SDK check failed.");
    builder.Services.AddHostedService<SoumaMonitor>();
#else
    throw new PlatformNotSupportedException("The installed Souma SDK requires win-x86.");
#endif
}
builder.Services.AddWindowsService(o => o.ServiceName = "SoumaPrinter.Service");
var app = await builder.Services.AddApplicationAsync<WorkerModule>();
using var host = builder.Build();
await app.InitializeAsync(host.Services);
try { await host.RunAsync(); } finally { await app.ShutdownAsync(); }
[DependsOn(typeof(SoumaDataModule), typeof(SoumaApplicationModule))]
public class WorkerModule : AbpModule { }


