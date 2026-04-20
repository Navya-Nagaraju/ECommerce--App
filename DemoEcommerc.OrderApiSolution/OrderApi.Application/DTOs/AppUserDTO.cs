using System.ComponentModel.DataAnnotations;
namespace OrderApi.Application.DTOs
{
    public record AppUserDTO(
        int Id,
        [Required] string Name,
        [Required] string TelephoneNumber,
        [Required, EmailAddress] string Email,
        [Required] string Password,
        [Required] string Role
    )
    {
        internal string Address;
    }
}

