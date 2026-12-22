using Microsoft.AspNetCore.Identity;

namespace SalesAPI.Models
{
    // By using IdentityUser, we inherit id, username, email, passwordHash, and phonenumber.
    // Here we tell c# that ApplicationUser is a special verision of IdentityUser
    public class ApplicationUser : IdentityUser
    {
        
    }
}