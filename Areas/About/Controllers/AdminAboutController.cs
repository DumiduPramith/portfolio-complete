using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.Profiles.Models;
using porfolio_mongo_db.Data;

namespace porfolio_mongo_db.Areas.About.Controllers
{
    [Route("api/admin/")]
    [Authorize]
    [ApiController]
    public class AdminAboutController : ControllerBase
    {
        private readonly IMongoCollection<Profile> _profile;
        public AdminAboutController(MongoDbService mongoDbService)
        {
            _profile = mongoDbService.Database.GetCollection<Profile>("Profiles");
        }

        [HttpGet("about/retrieve")]
        public IActionResult GetAbout()
        {
            var filter = Builders<Profile>.Filter.Eq(p => p.IsActive, true);
            var activeProfile = _profile.Find(filter).FirstOrDefault();
            if (activeProfile == null)
            {
                return NotFound("No Active profile found");
            }
            var aboutOptions = activeProfile.AboutOptions;
            aboutOptions.ProfilePictureUrl = activeProfile.HomeOptions.ProfilePictureUrl;
            return Ok(aboutOptions);
        }
    }
}
