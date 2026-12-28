using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using porfolio_mongo_db.Areas.Home.Services;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.About.Models;
using porfolio_mongo_db.Areas.Profiles.Models;
using porfolio_mongo_db.Data;

namespace porfolio_mongo_db.Areas.About.Controllers
{
    [Route("api/about/")]
    [Authorize]
    [ApiController]
    public class AboutUpdateController : ControllerBase
    {
        private IMongoCollection<Profile> _profile;
        public AboutUpdateController(MongoDbService mongoDbService)
        {
            _profile = mongoDbService.Database.GetCollection<Profile>("Profiles");
        }

        [HttpPut("update")]
        public IActionResult UpdateAbout([FromBody] AboutOptions aboutOptions)
        {
            var filter = Builders<Profile>.Filter.Eq(p => p.IsActive, true);
            var activeProfile = _profile.Find(filter).FirstOrDefault();
            if (activeProfile == null)
            {
                return NotFound(new { message = "No Active profile found" });
            }
            foreach (var card in aboutOptions.TechStack.Concat(aboutOptions.Tools))
            {
                card.IconUrl = ImageHelper.SaveIfDataUrl(card.IconUrl, "skills");
            }

            activeProfile.AboutOptions = aboutOptions;
            _profile.ReplaceOne(filter, activeProfile);
            return Ok(new { message = "About updated successfully" });
        }
    }
}
