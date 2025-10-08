namespace CarRentalApi.Services
{
    public class TruckPriceCalculator : IPriceCalculator
    {
        public decimal Calculate(decimal baseDayRental, decimal baseKmPrice, int numberOfDays, int numberOfKm)
        {
            return baseDayRental * numberOfDays * 1.5m + baseKmPrice * numberOfKm * 1.5m;
        }
    }
}