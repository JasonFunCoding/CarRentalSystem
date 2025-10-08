using CarRentalApi.Models;


namespace CarRentalApi.Services
{
    public interface IPriceCalculatorFactory
    {
        IPriceCalculator Create(CarCategory category);
    }
}
