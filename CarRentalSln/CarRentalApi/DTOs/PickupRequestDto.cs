using CarRentalApi.Models;
using System.ComponentModel.DataAnnotations;

namespace CarRentalApi.DTOs
{
    public class PickupRequestDto
    {
        [Required]
        [RegularExpression("^[0-9]{12}$")]
        public string CustomerSocialSecurityNumber { get; set; }
        [Required]
        [EnumDataType(typeof(CarCategory), ErrorMessage = "Invalid CarCategory")]
        public CarCategory CarCategory { get; set; }
        [Required]
        public int PickupMeter { get; set; }
    }
}