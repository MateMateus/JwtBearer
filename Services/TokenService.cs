using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JwtBearer.Models;
using Microsoft.IdentityModel.Tokens;

namespace JwtBearer.Services;


public class TokenService
{
    private SigningCredentials? credentials;

    public string Generate(User user)
    {
        //cria uma instance do JwtSecurityTokenHandler
        var handler = new JwtSecurityTokenHandler();

        var key = Encoding.UTF8.GetBytes(Configuration.PrivateKey);

        new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = GenerateClaims(user),
            SigningCredentials = credentials,   
            Expires = DateTime.UtcNow.AddHours(2),
        };

        //gera um token 
        var token = handler.CreateToken(tokenDescriptor);

        //gera uma string do token
        return handler.WriteToken(token);

    }

    private static ClaimsIdentity GenerateClaims(User user)
    {
        var ci = new ClaimsIdentity();
        ci.AddClaim(new Claim(ClaimTypes.Name, user.Email));
        foreach (var role in user.Roles)
            ci.AddClaim(new Claim(ClaimTypes.Role, role));

        ci.AddClaim(new Claim("Fruta", "Banana"));

        return ci;
    }


}
