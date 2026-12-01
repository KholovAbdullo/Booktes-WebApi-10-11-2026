using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class TokenService(IConfiguration configuration)
{
    private IConfiguration configuration1 = configuration;
    public string CreateToken(AppUser appUser)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, appUser.Id.ToString()),
            new Claim(ClaimTypes.Name, appUser.Username)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration1["Jwt:Key"]!));
        var res = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: configuration1["Jwt:Issuer"],
            audience: configuration1["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(60),
            signingCredentials: res
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
