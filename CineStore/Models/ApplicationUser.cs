using Microsoft.AspNetCore.Identity;

namespace CineStore.Models;

public class ApplicationUser : IdentityUser
{
    public string? City { get; set; }
}