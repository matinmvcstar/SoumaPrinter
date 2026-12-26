using Volo.Abp.TenantManagement;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;
using Volo.Abp.Identity;
using Volo.Abp.PermissionManagement;

internal static class FirstAccount
{
    internal static async Task CreateAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var repository = sp.GetRequiredService<ITenantRepository>();
        var units = sp.GetRequiredService<IUnitOfWorkManager>();
        using (var check = units.Begin())
        {
            if (await repository.GetCountAsync() != 0)
            {
                Console.WriteLine("An organization already exists. Setup cancelled.");
                return;
            }
            await check.CompleteAsync();
        }
        Console.Write("Organization: ");
        var name = Console.ReadLine()?.Trim();
        Console.Write("Username: ");
        var login = Console.ReadLine()?.Trim();
        Console.Write("Email: ");
        var email = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 64 ||
            string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Organization, username and email are required.");
            return;
        }
        var password = Secret("Password: ");
        if (password.Length < 12 || password != Secret("Confirm password: "))
        {
            Console.WriteLine("Use at least 12 characters and matching passwords.");
            return;
        }

        using var unit = units.Begin(requiresNew: true, isTransactional: true);
        if (await repository.GetCountAsync() != 0) return;
        var org = await sp.GetRequiredService<TenantManager>().CreateAsync(name);
        await repository.InsertAsync(org, true);
        using var tenant = sp.GetRequiredService<ICurrentTenant>().Change(org.Id, org.Name);
        var user = new IdentityUser(Guid.NewGuid(), login, email, org.Id);
        user.SetIsActive(true);
        var result = await sp.GetRequiredService<IdentityUserManager>().CreateAsync(user, password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) Console.WriteLine(error.Code);
            return;
        }
        await sp.GetRequiredService<IPermissionGrantRepository>().InsertAsync(
            new PermissionGrant(Guid.NewGuid(), "Souma.Monitor", "U", user.Id.ToString(), org.Id), true);
        await unit.CompleteAsync();
        Console.WriteLine("Organization and dashboard account created.");
    }

    private static string Secret(string prompt)
    {
        Console.Write(prompt);
        var input = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace && input.Length > 0) input.Length--;
            if (!char.IsControl(key.KeyChar) && input.Length < 1024) input.Append(key.KeyChar);
        }
        Console.WriteLine();
        return input.ToString();
    }
}
