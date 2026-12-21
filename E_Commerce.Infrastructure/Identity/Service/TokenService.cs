using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_Commerce.Infrastructure.Identity.Service
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;

        public TokenService(IOptions<JwtSettings> options)
        {
            _jwtSettings = options.Value;
        }
        public string CreateToken(string userId , string email , string userName , IReadOnlyList<string> Roles)
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, userName),
            };

            claims.AddRange(Roles.Select(e => new Claim(ClaimTypes.Role , e)));


            var secretKey = _jwtSettings.SecretKey;
            if ( string.IsNullOrWhiteSpace(secretKey) )
                throw new InvalidOperationException("JWT SecretKey Is Missing");
            if ( secretKey.Length < 32 )
                throw new InvalidOperationException("JWT SecretKey Is Too Short");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var crediential = new SigningCredentials(key , SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
            (
                issuer: _jwtSettings.Issuer ,
                audience: _jwtSettings.Audience ,
                signingCredentials: crediential ,
                claims: claims ,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class JwtSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationMinutes { get; set; }
    }
}
