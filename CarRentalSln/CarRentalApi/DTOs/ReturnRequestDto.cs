using System.ComponentModel.DataAnnotations;

namespace CarRentalApi.DTOs
{
    public class ReturnRequestDto
    {
        [Required]
        public string BookingNumber { get; set; }

        [Required]
        public int ReturnMeter { get; set; }
    }
}