using Microsoft.AspNetCore.Identity;

namespace DocsPortal.Core.Models;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public string PreferredLanguage { get; set; } = "en";
    public string Theme { get; set; } = "system";
}
