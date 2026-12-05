using IntraBank.Data;

public partial class Program
{
    private static async Task ConfigureDevelopmentEnvironmentAsync(
        WebApplication app)
    {
        app.MapOpenApi();

        using IServiceScope serviceScope = app.Services.CreateScope();
        IntraBankDbContext intraBankDbContext =
            serviceScope.ServiceProvider
                .GetRequiredService<IntraBankDbContext>();

        await IntraBankDbSeedingScript.SeedAsync(intraBankDbContext);
    }
}
