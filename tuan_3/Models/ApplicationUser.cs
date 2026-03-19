using Microsoft.AspNetCore.Identity;

namespace tuan_3.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public int Age { get; set; }
    }
}
