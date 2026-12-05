// JWT STUDY REFERENCES
//
// Fundamentals: what a JWT is, its header/payload/signature structure,
// and how bearer tokens are used:
// https://jwt.io/introduction
//
// The JWT standard (RFC 7519), including registered claims such as
// sub (subject), exp (expiration), nbf (not before), and jti (JWT ID):
// https://www.rfc-editor.org/rfc/rfc7519
//
// Microsoft: configure and validate JWT bearer tokens in ASP.NET Core:
// https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication
//
// Microsoft API references for the token-generation steps in this file:
// Claim constructors:
// https://learn.microsoft.com/dotnet/api/system.security.claims.claim.-ctor
// JwtRegisteredClaimNames:
// https://learn.microsoft.com/dotnet/api/system.identitymodel.tokens.jwt.jwtregisteredclaimnames
// SymmetricSecurityKey:
// https://learn.microsoft.com/dotnet/api/microsoft.identitymodel.tokens.symmetricsecuritykey.-ctor
// SigningCredentials:
// https://learn.microsoft.com/dotnet/api/microsoft.identitymodel.tokens.signingcredentials.-ctor
// JwtSecurityToken constructor:
// https://learn.microsoft.com/dotnet/api/system.identitymodel.tokens.jwt.jwtsecuritytoken.-ctor
// JwtSecurityTokenHandler.WriteToken:
// https://learn.microsoft.com/dotnet/api/system.identitymodel.tokens.jwt.jwtsecuritytokenhandler.writetoken

using IntraBank.DTOs.Login;
using IntraBank.JWT.Configuration;
using IntraBank.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IntraBank.JWT.Services
{
    
    public class JWTService
    {
        
        private readonly JWTConfiguration _jwtConfiguration;

        public JWTService(
            IOptions<JWTConfiguration> jwtConfigurationOptions)
        {
            _jwtConfiguration = jwtConfigurationOptions.Value;
        }

        public ResponseLoginDTO GenerateToken(UserAccount userAccount)
        {
            
            // This is called a claim because this application/server
            // is making a signed claim about the authenticated user. 
            // Like: "This token belongs to this user account."
            List<Claim> claims = new List<Claim>()
            {
                // Sub - Is the user account represented by the token.
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    userAccount.UserAccountID.ToString()
                ),

                // customerId - Our custom claim linking it to the customer.
                new Claim(
                    "customerId",
                    userAccount.CustomerItBelongsToID.ToString()),

                // UniqueName - The user's login name.
                new Claim(
                    JwtRegisteredClaimNames.UniqueName,
                    userAccount.UserAccountLoginName),

                // Jti - A unique identifier for this particular token.
                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())

            };


            // We convert the secret key into bytes.
            byte[] secretKeyBytes = 
                Encoding.UTF8.GetBytes(_jwtConfiguration.SecretKey);

            // We then create a key used to sign the JWT.
            SymmetricSecurityKey symmetricSecurityKey = 
                new SymmetricSecurityKey(secretKeyBytes);

            // From there, we select HMAC-SHA256 as our signing algorithm
                // in this case.
            SigningCredentials signingCredentials = 
                new SigningCredentials(
                    symmetricSecurityKey,
                    SecurityAlgorithms.HmacSha256);

            // Store the current time once so all token 
            // times are consistent.
            DateTime issuedAtUtc = DateTime.UtcNow;

            DateTime expiresAtUtc = issuedAtUtc.AddMinutes(
                _jwtConfiguration.ExpirationMinutes
            );

            // Construct the JWT using its identity claims, 
            // lifetime, issuer, intended audience, and 
            // signing credentials.
            JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(
                issuer:                 _jwtConfiguration.Issuer,
                audience:               _jwtConfiguration.Audience,
                claims:                 claims,
                notBefore:              issuedAtUtc,
                expires:                expiresAtUtc,
                signingCredentials:     signingCredentials
            );


            // Finally, we serialize teh JWT object into the token
            // string that willb e returned to the frontend. 
            JwtSecurityTokenHandler jwtSecurityTokenHandler = 
                new JwtSecurityTokenHandler();

            string accessToken = 
                jwtSecurityTokenHandler.WriteToken(jwtSecurityToken);

            ResponseLoginDTO responseLoginDTO = new ResponseLoginDTO()
            {
                AccessToken             = accessToken,
                TokenType               = "Bearer",
                ExpiresAtUtc            = expiresAtUtc,
                UserAccountID           = userAccount.UserAccountID,
                CustomerItBelongsToID   = userAccount.CustomerItBelongsToID,
                UserAccountLoginName    = userAccount.UserAccountLoginName
            };

            return responseLoginDTO;

        }

    }

}
