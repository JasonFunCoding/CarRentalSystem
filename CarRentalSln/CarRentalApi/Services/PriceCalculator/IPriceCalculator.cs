namespace CarRentalApi.Services
{
    public interface IPriceCalculator
    {
        decimal Calculate(decimal baseDayRental, decimal baseKmPrice, int numberOfDays, int numberOfKm);
    }
}
