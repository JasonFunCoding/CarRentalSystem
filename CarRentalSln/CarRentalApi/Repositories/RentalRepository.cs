using CarRentalApi.Data;
using CarRentalApi.Exceptions;
using CarRentalApi.Models;
using Microsoft.EntityFrameworkCore;


namespace CarRentalApi.Services
{
    public class RentalRepository : IRentalRepository
    {
        private readonly AppDbContext _db;
        public RentalRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Rental rental)
        {
            try
            {
                await _db.Rentals.AddAsync(rental);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException e)
            {
                throw new DatabaseException($"Failed to create rental{rental.BookingNumber}", e);
            }
            catch (DbUpdateException e)
            {
                throw new DatabaseException($"Failed to create rental{rental.BookingNumber}", e);
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to create rental{rental.BookingNumber}", e);
            }
        }

        public async Task<Rental> GetByBookingNumberAsync(string bookingNumber)
        {
            try
            {
                return await _db.Rentals.FirstOrDefaultAsync(r => r.BookingNumber == bookingNumber);
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to get rental{bookingNumber}", e);
            }
        }

        public async Task UpdateAsync(Rental rental)
        {
            try
            {
                _db.Rentals.Update(rental);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException e)
            {
                throw new DatabaseException($"Failed to update rental {rental.BookingNumber}", e);
            }
            catch (DbUpdateException e)
            {
                throw new DatabaseException($"Failed to update rental {rental.BookingNumber}", e);
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to update rental {rental.BookingNumber}", e);
            }
        }
    }
}