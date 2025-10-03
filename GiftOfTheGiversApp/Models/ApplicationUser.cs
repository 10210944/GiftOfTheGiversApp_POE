using Microsoft.AspNetCore.Identity;

namespace GiftOfTheGiversApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Organisation { get; set; }
    }
}
