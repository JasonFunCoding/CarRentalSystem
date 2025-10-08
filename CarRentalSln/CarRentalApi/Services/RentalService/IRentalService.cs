using CarRentalApi.DTOs;

namespace CarRentalApi.Services
{
    public interface IRentalService
    {
        Task<string> RegisterPickupAsync(PickupRequestDto dto);
        Task<decimal> RegisterReturnAsync(ReturnRequestDto dto);
    }
}