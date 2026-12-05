using IntraBank.JWT.Configuration;
using IntraBank.JWT.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public partial class Program
{
    private static void RegisterJWTServiceAndConfiguration(
        WebApplicationBuilder builder)
    {
        IConfigurationSection jwtConfigurationSection =
            builder.Configuration.GetSection(
                JWTConfiguration.SectionName);

        builder.Services.Configure<JWTConfiguration>(
            jwtConfigurationSection);

        JWTConfiguration jwtConfiguration =
            jwtConfigurationSection.Get<JWTConfiguration>()
            ?? throw new InvalidOperationException(
                "The JWT configuration is missing!");

        if (Encoding.UTF8.GetByteCount(jwtConfiguration.SecretKey) < 32)
        {
            throw new InvalidOperationException(
                "The JWT secret key must be at least 32 bytes long.");
        }

        builder.Services.AddScoped<JWTService>();

        builder.Services
            .AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer((jwtBearerOptions) =>
            {
                jwtBearerOptions.TokenValidationParameters =
                    new TokenValidationParameters()
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtConfiguration.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtConfiguration.Audience,

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwtConfiguration.SecretKey)),

                        ClockSkew = TimeSpan.Zero
                    };
            });

        builder.Services.AddAuthorization();
    }
}
