using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using webapi.DTOs;

namespace webapi.Services;

public class TokenService
{
    private readonly string _issuer;
    private readonly string _audience;
    private readonly string _secretKey;
    private readonly string _signingAlgorithm;
    private readonly SymmetricSecurityKey _securityKey;

    public TokenService(IConfiguration configuration)
    {
        _issuer = configuration["JwtSettings:Issuer"]!;
        _audience = configuration["JwtSettings:Audience"]!;
        _secretKey = configuration["JwtSettings:SecretKey"]!;
        _signingAlgorithm = SecurityAlgorithms.HmacSha256;
        _securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
    }

    public string GenerateJwtToken(string userInfoId, string permissions)
    {
        var signingCredentials = new SigningCredentials(_securityKey, _signingAlgorithm);

        var claims = new[]
        {
            new Claim("UserInfoId", userInfoId),
            new Claim("Permissions", permissions)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = _issuer,
            Audience = _audience,
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.Now.AddHours(2),
            SigningCredentials = signingCredentials
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }

    public UserDTO GetUser(ClaimsPrincipal user)
    {
        var userInfoIdClaim = user.FindFirst("UserInfoId");
        var permissionsClaim = user.FindFirst("Permissions");

        var userInfoId = userInfoIdClaim?.Value ?? "0";
        var permission = permissionsClaim?.Value ?? "";

        return new UserDTO
        {
            UserInfoId = int.Parse(userInfoId),
            Permissions = permission
        };
    }
}
