using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.Profiles.Models;
using porfolio_mongo_db.Data;

namespace porfolio_mongo_db.Areas.Contact.Controllers
{
    [Route("api/")]
    [Authorize]
    [ApiController]
    public class AdminRetrieveContactController : ControllerBase
    {
        private readonly IMongoCollection<Profile> _profile;
        public AdminRetrieveContactController(MongoDbService mongoDbService)
        {
            _profile = mongoDbService.Database.GetCollection<Profile>("Profiles");
        }

        [HttpGet("admin/contact/retrieve")]
        public IActionResult GetContact()
        {
            var filter = Builders<Profile>.Filter.Eq(p => p.IsActive, true);
            var activeProfile = _profile.Find(filter).FirstOrDefault();
            if (activeProfile == null)
            {
                return NotFound("No Active profile found");
            }
            var contactOptions = activeProfile.ContactOptions;
            return Ok(contactOptions);
        }
    }
}
