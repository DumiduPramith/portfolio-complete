using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.Users.Models;
using porfolio_mongo_db.Data;

namespace porfolio_mongo_db.Areas.Users.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IMongoCollection<User> _users;
        public RegisterController(MongoDbService mongoDbService)
        {
            _users = mongoDbService.Database.GetCollection<User>("Users");
        }

        [HttpPost]
        public async Task<ActionResult> RegisterCustomer(RegisterRequest request)
        {
            // every account can edit the site, so only the first one can be created
            if (await _users.Find(_ => true).AnyAsync())
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "An admin account already exists" });
            }

            var user = new User
            {
                Username = request.Username,
                Email = request.Email.Trim().ToLowerInvariant(),
            };
            user.Password = new PasswordHasher<User>().HashPassword(user, request.Password);
            await _users.InsertOneAsync(user);
            return Ok(new { message = "Register Success" });
        }
    }
}
