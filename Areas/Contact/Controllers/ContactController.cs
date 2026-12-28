using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.Profiles.Models;
using porfolio_mongo_db.Data;
using porfolio_mongo_db.Utils;

namespace porfolio_mongo_db.Areas.Contact.Controllers
{
    [Route("api/")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IMongoCollection<Profile> _profile;
        public ContactController(MongoDbService mongoDbService)
        {
            _profile = mongoDbService.Database.GetCollection<Profile>("Profiles");
        }

        [HttpGet("contact/retrieve")]
        public IActionResult GetContact()
        {
            var filter = Builders<Profile>.Filter.Eq(p => p.IsActive, true);
            var activeProfile = _profile.Find(filter).FirstOrDefault();
            if (activeProfile == null)
            {
                return NotFound("No Active profile found");
            }
            var contactOptions = activeProfile.ContactOptions;
            contactOptions.Emails = contactOptions.Emails.Where(e => e.isActive).ToArray();

            var response = JsonSerializationHelper.SerializeWithoutIsActive(contactOptions);
            return Content(response, "application/json");
        }
    }
}
