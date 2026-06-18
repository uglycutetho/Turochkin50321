using Microsoft.AspNetCore.Identity;

namespace Turochkin50321.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? Avatar { get; set; } 
    }
}
