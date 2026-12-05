public partial class Program
{

    public static async Task Main(string[] args)
    {

        WebApplicationBuilder builder =
            WebApplication.CreateBuilder(args);

        // Register application services.
        builder.Services.AddOpenApi();
        RegisterDatabase(builder);
        builder.Services.AddControllers();
        RegisterJWTServiceAndConfiguration(builder);
        RegisterGeneralServices(builder);

        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            await ConfigureDevelopmentEnvironmentAsync(app);
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseCors(AngularDevelopmentCorsPolicy);

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        await app.RunAsync();

    }

}
