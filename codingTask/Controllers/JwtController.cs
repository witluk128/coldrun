using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace codingTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JwtController(IConfiguration cfg) : ControllerBase
    {
        [HttpGet("token")]
        public Results<Ok<string>, BadRequest> GetJwt()
        {
            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, "coldrunTest"),
                new Claim(ClaimTypes.Email, "test@coldrun.com"),
            };

            var psw = cfg["JWT:Secret"];
            var issuer = cfg["JWT:ValidIssuer"];
            var audience = cfg["JWT:ValidAudience"];
            var expiry = int.Parse(cfg["JWT:ExpiryInDays"] ?? "1");

            var jwtToken = new JwtSecurityToken(
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddDays(expiry),
                issuer: issuer,
                audience: audience,

                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(psw)),
                    SecurityAlgorithms.HmacSha256Signature)
            );

            var token = new JwtSecurityTokenHandler()
                .WriteToken(jwtToken);

            return TypedResults.Ok(token);
        }
    }
}
