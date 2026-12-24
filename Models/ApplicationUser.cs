using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Tazkara.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; private set; }
            = DateTimeOffset.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}