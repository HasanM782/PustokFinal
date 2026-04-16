using Microsoft.AspNetCore.Identity;

namespace WebAppPustok.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; } = null!;
    }
}
