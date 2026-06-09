using Microsoft.AspNetCore.Identity;

namespace BOBKOV.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? Avatar { get; set; }
    }
}
