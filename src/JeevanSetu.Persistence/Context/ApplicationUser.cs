using Microsoft.AspNetCore.Identity;

namespace JeevanSetu.Persistence.Context
{
    public sealed class ApplicationUser : IdentityUser
    {
        public string JeevanId { get; set; } = string.Empty;
    }
}
