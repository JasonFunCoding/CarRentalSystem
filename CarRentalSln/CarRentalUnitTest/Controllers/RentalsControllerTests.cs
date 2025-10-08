using CarRentalApi.Configurations;
using CarRentalApi.Controllers;
using CarRentalApi.DTOs;
using CarRentalApi.Models;
using CarRentalApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace CarRentalUnitTest.ControllersTests
{
    public class RentalsControllerTests
    {
        private readonly Mock<IRentalRepository> _repoMock;
        private readonly IPriceCalculatorFactory _factory;
        private readonly IOptions<RentalPricingOptions> _pricingOptions;
        private readonly IRentalService _service;
        private readonly RentalsController _rentalsController;

        public RentalsControllerTests()
        {
            _repoMock = new Mock<IRentalRepository>();
            _factory = new PriceCalculatorFactory();
            _pricingOptions = Options.Create(new RentalPricingOptions
            {
                BaseDayRental = 100m,
                BaseKmPrice = 1m
            });
             
            _service = new RentalService(_repoMock.Object, _factory, _pricingOptions);
            _rentalsController = new RentalsController(_service, new Mock<ILogger<RentalsController>>().Object);
        }


        [Fact]
        public async Task RegisterPickup_Returns_Created_With_BookingNumber()
        {
            var dto = new PickupRequestDto
            {
                CustomerSocialSecurityNumber = "19900101-3333",
                CarCategory = CarCategory.SmallCar,
                PickupMeter = 1000
            };

            // Act
            var result = await _rentalsController.RegisterPickup(dto);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(201, created.StatusCode);
        }

        [Fact]
        public async Task RegisterPickup_When_Service_Throws_InvalidOperation_Returns_Conflict()
        {
            // Arrange
            var serviceMock = new Mock<IRentalService>();
            var repoMock = new Mock<IRentalRepository>();
            var loggerMock = new Mock<ILogger<RentalsController>>();

            serviceMock.Setup(s => s.RegisterPickupAsync(It.IsAny<PickupRequestDto>()))
                       .ThrowsAsync(new InvalidOperationException("duplicate"));

            var controller = new RentalsController(serviceMock.Object, loggerMock.Object);

            var dto = new PickupRequestDto
            {
                CustomerSocialSecurityNumber = "19900101-3333",
                CarCategory = CarCategory.SmallCar,
                PickupMeter = 1000
            };

            // Act
            var result = await controller.RegisterPickup(dto);

            // Assert
            var conflict = Assert.IsType<ConflictObjectResult>(result);
            Assert.Equal(409, conflict.StatusCode);
        }

        [Fact]
        public async Task RegisterReturn_Returns_Ok_With_Price()
        {
            var booking = Guid.NewGuid().ToString();

            var existingRental = new Rental
            {
                BookingNumber = booking,
                CustomerSocialSecurityNumber = "19900101-1234",
                CarCategory = CarCategory.Combi,
                PickupDateTimeUtc = DateTime.UtcNow.AddDays(-2).ToUniversalTime(),
                PickupMeter = 1000
            };

            _repoMock.Setup(r => r.GetByBookingNumberAsync(booking))
                     .ReturnsAsync(existingRental);


            Rental updatedCaptured = null;
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Rental>()))
                     .Callback<Rental>(r => updatedCaptured = r)
                     .Returns(Task.CompletedTask);

            var dto = new ReturnRequestDto
            {
                BookingNumber = booking,
                ReturnMeter = 1200
            };

            // Act
            var result = await _rentalsController.RegisterReturn(dto);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);

            // optionally check returned payload contains price
            dynamic payload = ok.Value!;
            Assert.Contains("price = 590.0", payload.ToString());
        }

        [Fact]
        public async Task RegisterReturn_When_Service_Throws_NotFound_Returns_NotFound()
        {

            var booking = Guid.NewGuid().ToString();

            _repoMock.Setup(r => r.GetByBookingNumberAsync(booking))
                     .ReturnsAsync((Rental)null);

            var dto = new ReturnRequestDto
            {
                BookingNumber = booking,
                ReturnMeter = 1200
            };

            // Act
            var result = await _rentalsController.RegisterReturn(dto);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }
    }
}
