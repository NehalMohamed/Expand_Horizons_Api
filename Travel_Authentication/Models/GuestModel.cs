using System.ComponentModel.DataAnnotations;

namespace Travel_Authentication.Models
{
    public class GuestModel
    {
        [Required(ErrorMessage = "email is required")]
        public required string Email { get; set; }
    }
}
