using CarRentalApi.Models;

namespace CarRentalApi.Services
{
    public class PriceCalculatorFactory : IPriceCalculatorFactory
    {
        public IPriceCalculator Create(CarCategory category)
        {
            return category switch
            {
                CarCategory.SmallCar => new SmallCarPriceCalculator(),
                CarCategory.Combi => new CombiPriceCalculator(),
                CarCategory.Truck => new TruckPriceCalculator(),
                _ => throw new ArgumentOutOfRangeException(nameof(category), "Unknown car category")
            };
        }
    }
}