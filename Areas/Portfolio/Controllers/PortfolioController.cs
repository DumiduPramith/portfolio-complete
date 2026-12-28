using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.Profiles.Models;
using porfolio_mongo_db.Data;
using porfolio_mongo_db.Utils;

namespace porfolio_mongo_db.Areas.Portfolio.Controllers
{
    [Route("api/")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly IMongoCollection<Profile> _profile;
        public PortfolioController(MongoDbService mongoDbService)
        {
            _profile = mongoDbService.Database.GetCollection<Profile>("Profiles");
        }

        [HttpGet("portfolio/retrieve")]
        public IActionResult GetPortfolio()
        {
            var filter = Builders<Profile>.Filter.Eq(p => p.IsActive, true);
            var activeProfile = _profile.Find(filter).FirstOrDefault();
            if (activeProfile == null)
            {
                return NotFound("No Active profile found");
            }
            var portfolioOptions = activeProfile.PortfolioOptions;
            portfolioOptions.Projects = portfolioOptions.Projects.Where(p => p.IsActive).ToArray();

            foreach (var project in portfolioOptions.Projects)
            {
                //filter technologies
                project.Technologies = project.Technologies.Where(i => i.IsActive).ToArray();
                //filter project urls
                project.ProjectUrls = project.ProjectUrls.Where(i => i.IsActive && !string.IsNullOrEmpty(i.Url)).ToArray();
            }

            var response = JsonSerializationHelper.SerializeWithoutIsActive(portfolioOptions);
            return Content(response, "application/json");
        }
    }
}
