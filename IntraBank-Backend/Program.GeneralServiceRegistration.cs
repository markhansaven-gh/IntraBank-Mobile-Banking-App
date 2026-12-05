using IntraBank.Models;
using IntraBank.Services.Hashing;
using IntraBank.Services.Validation.AccountTransaction;
using IntraBank.Services.Validation.ProfilePic;
using IntraBank.Services.Validation.UserAccount;
using Microsoft.AspNetCore.Identity;

public partial class Program
{
    private const string AngularDevelopmentCorsPolicy =
        "AngularDevelopmentCorsPolicy";

    private static void RegisterGeneralServices(
        WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy(
                AngularDevelopmentCorsPolicy,
                policy => policy
                    .WithOrigins(
                        "http://localhost:4200",
                        "https://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });

        builder.Services.AddScoped<PasswordValidationService>();
        builder.Services.AddScoped<PasswordHashingService>();
        builder.Services.AddScoped<ProfilePicValidationService>();
        builder.Services.AddScoped<TransactionAmountValidationService>();
        builder.Services.AddScoped<TransactionDescriptionValidationService>();
        builder.Services.AddScoped<TransactionTrackingNumberValidationService>();
        builder.Services.AddScoped<IPasswordHasher<UserAccount>,
            PasswordHasher<UserAccount>>();
    }
}
