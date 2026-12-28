using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.Users.Models;
using porfolio_mongo_db.Data;

namespace porfolio_mongo_db.Areas.Users.Controllers
{
    [Route("api/auth/")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IMongoCollection<User> _users;
        private readonly SymmetricSecurityKey _jwtKey;

        public LoginController(MongoDbService mongoDbService, SymmetricSecurityKey jwtKey)
        {
            _users = mongoDbService.Database.GetCollection<User>("Users");
            _jwtKey = jwtKey;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _users.Find(u => u.Email == email).FirstOrDefaultAsync();
            if (user == null || new PasswordHasher<User>().VerifyHashedPassword(user, user.Password, request.Password)
                == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new { message = "Email or password is incorrect" });
            }

            var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(JwtRegisteredClaimNames.Sub, user.Id) }),
                Expires = DateTime.UtcNow.AddHours(12),
                SigningCredentials = new SigningCredentials(_jwtKey, SecurityAlgorithms.HmacSha256),
            });

            return Ok(new
            {
                status = "success",
                token,
                user = new { userId = user.Id, userName = user.Username, email = user.Email },
            });
        }
    }
}
