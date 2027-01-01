using MiniStripe.Domain;
using System.ComponentModel.DataAnnotations;

namespace MiniStripe.DTOs
{
    public class CreateAccountDto
    {
        [Required(ErrorMessage = "Owner's name is required")]
        public required string OwnerName { get; set; }
        [EnumDataType(typeof(Currency))]
        public Currency Currency { get; set; }
    }
}
