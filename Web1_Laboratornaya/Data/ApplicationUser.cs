using Microsoft.AspNetCore.Identity;

namespace Web1_Laboratornaya.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? Avatar { get; set; }
        public string MimeType { get; set; } = string.Empty;
    }
}
