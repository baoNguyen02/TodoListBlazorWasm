using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TodoList.API.Models
{
    public class User : IdentityUser<Guid>
    {
        [MaxLength(250)]
        [Required]
        public string FistName { get; set; }
        [MaxLength(250)]
        [Required]
        public string LastName { get; set; }
    }
}
