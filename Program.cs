using IntraBank.Data;
using IntraBank.Models;
using IntraBank.Services.Hashing;
using IntraBank.Services.Validation.AccountTransaction;
using IntraBank.Services.Validation.ProfilePic;
using IntraBank.Services.Validation.UserAccount;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

string connectionString = builder.Configuration.GetConnectionString("IntraBankConnection")
    ?? throw new InvalidOperationException(
        "The IntraBank database connection string is missing!");

builder.Services.AddDbContext<IntraBankDbContext>(options =>
{
   options.UseSqlServer(connectionString); 
});

builder.Services.AddControllers();
builder.Services.AddScoped<PasswordValidationService>();
builder.Services.AddScoped<PasswordHashingService>();
builder.Services.AddScoped<ProfilePicValidationService>();
builder.Services.AddScoped<TransactionAmountValidationService>();
builder.Services.AddScoped<TransactionDescriptionValidationService>();
builder.Services.AddScoped<TransactionTrackingNumberValidationService>();
builder.Services.AddScoped<IPasswordHasher<UserAccount>,
    PasswordHasher<UserAccount>>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using IServiceScope serviceScope = app.Services.CreateScope();
    IntraBankDbContext intraBankDbContext =
        serviceScope.ServiceProvider
            .GetRequiredService<IntraBankDbContext>();

    await IntraBankDbSeedingScript.SeedAsync(intraBankDbContext);
}


app.MapControllers();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.Run();
