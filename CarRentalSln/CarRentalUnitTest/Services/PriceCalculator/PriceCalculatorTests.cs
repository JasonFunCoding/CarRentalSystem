using CarRentalApi.Services;
using CarRentalApi.Models;

namespace CarRentalUnitTest.Services.PriceCalculatorTests
{
    public class PriceCalculatorTests
    {
        [Fact]
        public void SmallCarPriceCalculator_Should_Calculate_Correctly()
        {
            var calc = new SmallCarPriceCalculator();
            var result = calc.Calculate(100m, 2m, 3, 50);
            Assert.Equal(300m, result);
        }


        [Fact]
        public void CombiPriceCalculator_Should_Calculate_Correctly()
        {
            var calc = new CombiPriceCalculator();
            var result = calc.Calculate(100m, 2m, 2, 100);
            var expected = 100m * 2 * 1.3m + 2m * 100m;
            Assert.Equal(expected, result);
        }


        [Fact]
        public void TruckPriceCalculator_Should_Calculate_Correctly()
        {
            var calc = new TruckPriceCalculator();
            var result = calc.Calculate(100m, 2m, 2, 100);
            var expected = 100m * 2 * 1.5m + 2m * 100m * 1.5m;
            Assert.Equal(expected, result);
        }


        [Fact]
        public void PriceCalculatorFactory_Should_Return_Correct_Calculator()
        {
            var factory = new PriceCalculatorFactory();


            var smallCarCalc = factory.Create(CarCategory.SmallCar);
            Assert.IsType<SmallCarPriceCalculator>(smallCarCalc);


            var combiCalc = factory.Create(CarCategory.Combi);
            Assert.IsType<CombiPriceCalculator>(combiCalc);


            var truckCalc = factory.Create(CarCategory.Truck);
            Assert.IsType<TruckPriceCalculator>(truckCalc);
        }


        [Fact]
        public void PriceCalculatorFactory_Should_Throw_For_Invalid_Category()
        {
            var factory = new PriceCalculatorFactory();
            Assert.Throws<ArgumentOutOfRangeException>(() => factory.Create((CarCategory)999));
        }
    }

}
