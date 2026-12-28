using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.Contact.Models;
using porfolio_mongo_db.Areas.Profiles.Models;
using porfolio_mongo_db.Data;

namespace porfolio_mongo_db.Areas.Contact.Controllers
{
    [Route("api/admin/")]
    [Authorize]
    [ApiController]
    public class ContactUpdateController : ControllerBase
    {
        private readonly IMongoCollection<Profile> _profile;

        public ContactUpdateController(MongoDbService mongoDbService)
        {
            _profile = mongoDbService.Database.GetCollection<Profile>("Profiles");
        }

        [HttpPut("contact/update")]
        public IActionResult UpdateContact(ContactOptions contactOptions)
        {
            var filter = Builders<Profile>.Filter.Eq(p => p.IsActive, true);
            var activeProfile = _profile.Find(filter).FirstOrDefault();
            if (activeProfile == null)
            {
                return NotFound("No Active profile found");
            }
            activeProfile.ContactOptions = contactOptions;
            _profile.ReplaceOne(filter, activeProfile);
            return Ok(new { message = "Contact options updated successfully" });
        }
    }
}
