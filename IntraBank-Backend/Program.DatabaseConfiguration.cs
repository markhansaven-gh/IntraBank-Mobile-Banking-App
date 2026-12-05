using IntraBank.Data;
using Microsoft.EntityFrameworkCore;

public partial class Program
{
    private static void RegisterDatabase(
        WebApplicationBuilder builder)
    {
        string connectionString = builder.Configuration
            .GetConnectionString("IntraBankConnection")
            ?? throw new InvalidOperationException(
                "The IntraBank database connection string is missing!");

        builder.Services.AddDbContext<IntraBankDbContext>((options) =>
        {
            options.UseSqlServer(connectionString);
        });
    }
}
