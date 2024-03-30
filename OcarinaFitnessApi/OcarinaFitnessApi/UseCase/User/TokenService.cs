using Microsoft.IdentityModel.Tokens;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace OcarinaFitnessApi.UseCase.User
{
    public class TokenService
    {
        public string GenerateToken(UserEntity user)
        {
            Claim[] claims = new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim("username", user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("consecutiveDays", user.ConsecutiveDays.ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("FJH2319I21Nas31211ASC121412C4ASFAFAdO1NG"));

            var signingCredentials =
                new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
                (
                expires: DateTime.Now.AddDays(2),
                claims: claims,
                signingCredentials: signingCredentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}