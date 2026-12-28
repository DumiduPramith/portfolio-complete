using System.ComponentModel.DataAnnotations;

namespace porfolio_mongo_db.Areas.Users.Models
{
    public class RegisterRequest
    {
        public string Username { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [MinLength(8)]
        public string Password { get; set; }
    }
}
