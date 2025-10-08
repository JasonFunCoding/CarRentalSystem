using System.ComponentModel.DataAnnotations;


namespace CarRentalApi.Models
{
    public class Rental
    {
        [Key]
        public string BookingNumber { get; set; } = Guid.NewGuid().ToString(); 
        public string CustomerSocialSecurityNumber { get; set; }
        public CarCategory CarCategory { get; set; }
        public DateTime PickupDateTimeUtc { get; set; }
        public int PickupMeter { get; set; }
        public DateTime? ReturnDateTimeUtc { get; set; }
        public int? ReturnMeter { get; set; }
        public decimal? Price { get; set; }
    }
}