using CarRentalApi.Models;

namespace CarRentalApi.Services
{
    public interface IRentalRepository
    {
        Task AddAsync(Rental rental);
        Task<Rental> GetByBookingNumberAsync(string bookingNumber);
        Task UpdateAsync(Rental rental);
    }
}