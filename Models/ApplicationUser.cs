using Microsoft.AspNetCore.Identity;

namespace WebPersonagens.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NomeCompleto { get; set; }
    }
}