using CarRentalApi.Configurations;
using CarRentalApi.DTOs;
using CarRentalApi.Models;
using Microsoft.Extensions.Options;

namespace CarRentalApi.Services
{
    public class RentalService : IRentalService
    {
        private readonly IRentalRepository _repo;
        private readonly IPriceCalculatorFactory _factory;
        private readonly RentalPricingOptions _pricing;

        public RentalService(IRentalRepository repo, IPriceCalculatorFactory factory, IOptions<RentalPricingOptions> pricing)
        {
            _repo = repo;
            _factory = factory;
            _pricing = pricing.Value;
        }

        public async Task<string> RegisterPickupAsync(PickupRequestDto dto)
        {
            var rental = new Rental
            {
                CustomerSocialSecurityNumber = dto.CustomerSocialSecurityNumber,
                CarCategory = dto.CarCategory,
                PickupDateTimeUtc = DateTime.UtcNow,
                PickupMeter = dto.PickupMeter
            };
            await _repo.AddAsync(rental);
            return rental.BookingNumber;
        }

        public async Task<decimal> RegisterReturnAsync(ReturnRequestDto dto)
        {
            var rental = await _repo.GetByBookingNumberAsync(dto.BookingNumber);
            if (rental == null)
                throw new KeyNotFoundException("Rental with booking number not found");
            if (rental.ReturnDateTimeUtc.HasValue)
                throw new ArgumentException("Rental has already been returned");

            if (dto.ReturnMeter < rental.PickupMeter)
                throw new ArgumentException("Return meter cannot be less than pickup meter");

            rental.ReturnDateTimeUtc = DateTime.UtcNow;
            rental.ReturnMeter = dto.ReturnMeter;

            var days = (int)Math.Ceiling((rental.ReturnDateTimeUtc.Value - rental.PickupDateTimeUtc).TotalDays);
            days = Math.Max(days, 1);
            var km = rental.ReturnMeter.Value - rental.PickupMeter;

            var calculator = _factory.Create(rental.CarCategory);
            var price = calculator.Calculate(_pricing.BaseDayRental, _pricing.BaseKmPrice, days, km);

            rental.Price = decimal.Round(price, 2);
            await _repo.UpdateAsync(rental);

            return rental.Price.Value;
        }
    }
}
