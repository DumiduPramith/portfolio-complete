using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using porfolio_mongo_db.Areas.Home.Services;
using MongoDB.Driver;
using porfolio_mongo_db.Areas.Portfolio.Models;
using porfolio_mongo_db.Areas.Profiles.Models;
using porfolio_mongo_db.Data;

namespace porfolio_mongo_db.Areas.Portfolio.Controllers
{
    [Route("api/admin/")]
    [Authorize]
    [ApiController]
    public class AdminUpdatePortfolioController : ControllerBase
    {
        private readonly IMongoCollection<Profile> _profile;

        public AdminUpdatePortfolioController(MongoDbService mongoDbService)
        {
            _profile = mongoDbService.Database.GetCollection<Profile>("Profiles");
        }

        [HttpPut("portfolio/update")]
        public IActionResult UpdatePortfolio([FromBody] PortfolioOptions portfolioOptions)
        {
            var filter = Builders<Profile>.Filter.Eq(p => p.IsActive, true);
            var activeProfile = _profile.Find(filter).FirstOrDefault();
            if (activeProfile == null)
            {
                return NotFound(new { message = "No Active profile found" });
            }
            foreach (var image in portfolioOptions.Projects.Select(p => p.Image))
            {
                var url = ImageHelper.SaveIfDataUrl(image.url, "projects");
                if (url != image.url)
                {
                    // shortcut: no separate thumbnail, add one if project images make the site slow
                    image.url = image.smallUrl = url;
                }
            }

            activeProfile.PortfolioOptions = portfolioOptions;
            _profile.ReplaceOne(filter, activeProfile);
            return Ok(new { message = "Portfolio Updated" });
        }
    }
}
