using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

public class TokenService
{
    private readonly string _key; // Khóa bí mật dùng để mã hóa token

    public TokenService(string key)
    {
        _key = key;
    }

    public string GenerateToken(int userId)
    {
        // Tạo thông tin người dùng
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, "admin") // Có thể thay đổi theo tên người dùng
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "https://api.example.com", // Thay đổi nếu cần
            audience: "https://api.example.com", // Thay đổi nếu cần
            claims: claims,
            expires: DateTime.Now.AddMinutes(30),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
