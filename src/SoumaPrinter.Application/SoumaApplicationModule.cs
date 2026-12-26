using Volo.Abp.Modularity;
namespace SoumaPrinter;

[DependsOn(typeof(SoumaDomainModule))]
public class SoumaApplicationModule : AbpModule { }
