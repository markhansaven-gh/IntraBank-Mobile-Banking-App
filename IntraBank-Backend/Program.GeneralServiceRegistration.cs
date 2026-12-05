using IntraBank.Models;
using IntraBank.Services.Hashing;
using IntraBank.Services.Validation.AccountTransaction;
using IntraBank.Services.Validation.ProfilePic;
using IntraBank.Services.Validation.UserAccount;
using Microsoft.AspNetCore.Identity;

public partial class Program
{
    private static void RegisterGeneralServices(
        WebApplicationBuilder builder)
    {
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
