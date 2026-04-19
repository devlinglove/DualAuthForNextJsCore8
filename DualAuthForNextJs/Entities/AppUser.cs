using Microsoft.AspNetCore.Identity;

namespace DualAuthForNextJs.Entities
{
    public class AppUser: IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
