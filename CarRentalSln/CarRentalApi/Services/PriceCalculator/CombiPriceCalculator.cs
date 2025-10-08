namespace CarRentalApi.Services
{
    public class CombiPriceCalculator : IPriceCalculator
    {
        public decimal Calculate(decimal baseDayRental, decimal baseKmPrice, int numberOfDays, int numberOfKm)
        {
            return baseDayRental * numberOfDays * 1.3m + baseKmPrice * numberOfKm;
        }
    }
}