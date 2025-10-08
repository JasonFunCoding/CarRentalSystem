namespace CarRentalApi.Services
{
    public class SmallCarPriceCalculator : IPriceCalculator
    {
        public decimal Calculate(decimal baseDayRental, decimal baseKmPrice, int numberOfDays, int numberOfKm)
        {
            return baseDayRental * numberOfDays;
        }
    }
}