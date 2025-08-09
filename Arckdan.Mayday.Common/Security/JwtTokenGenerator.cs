using Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Account;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Arckdan.Mayday.Common.Security;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    #region attributes

    private readonly IConfiguration _configuration;

    #endregion

    #region constructors

    /// <summary>
    /// JwtTokenGenerator class constructor
    /// </summary>
    /// <param name="configuration">Application configuration containing the necessary keys for token generation.</param>
    public JwtTokenGenerator(IConfiguration configuration)
        => _configuration = configuration;

    #endregion

    #region methods

    public string GenerateToken(IAccountLdapEntity user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"]);

        var claims = new[]
        {
           new Claim(ClaimTypes.NameIdentifier, user.AccountLdapUserId),
           new Claim(ClaimTypes.Name, user.AccountLdapUserName),
           new Claim(ClaimTypes.Role, user.AccountLdapUserRole)
       };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    #endregion
}
