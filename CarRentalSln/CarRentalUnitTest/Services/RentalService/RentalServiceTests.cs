using CarRentalApi.Configurations;
using CarRentalApi.DTOs;
using CarRentalApi.Models;
using CarRentalApi.Services;
using Microsoft.Extensions.Options;
using Moq;

namespace CarRentalUnitTest.Services.RentalServiceTests
{
    public class RentalServiceTests
    {
        private readonly Mock<IRentalRepository> _repoMock;
        private readonly IPriceCalculatorFactory _factory;
        private readonly IOptions<RentalPricingOptions> _pricingOptions;

        public RentalServiceTests()
        {
            _repoMock = new Mock<IRentalRepository>();
            _factory = new PriceCalculatorFactory();
            _pricingOptions = Options.Create(new RentalPricingOptions
            {
                BaseDayRental = 100m,
                BaseKmPrice = 1m
            });
        }

        [Fact]
        public async Task RegisterPickupAsync_Should_Create_Rental_And_Call_AddAsync()
        {
            // Arrange
            var service = new RentalService(_repoMock.Object, _factory, _pricingOptions);

            var dto = new PickupRequestDto
            {
                CustomerSocialSecurityNumber = "19900101-1234",
                CarCategory = CarCategory.SmallCar,
                PickupMeter = 1500
            };

            Rental captured = null;
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Rental>()))
                     .Callback<Rental>(r => captured = r)
                     .Returns(Task.CompletedTask);

            // Act
            await service.RegisterPickupAsync(dto);

            // Assert
            _repoMock.Verify(r => r.AddAsync(It.IsAny<Rental>()), Times.Once);
            Assert.NotNull(captured);
            Assert.Equal(dto.CustomerSocialSecurityNumber, captured.CustomerSocialSecurityNumber);
            Assert.Equal(dto.CarCategory, captured.CarCategory);
            Assert.Equal(dto.PickupMeter, captured.PickupMeter);
            Assert.True(Guid.TryParse(captured.BookingNumber, out _)); // BookingNumber is GUID string
            Assert.NotNull(captured.PickupDateTimeUtc);
        }

        [Fact]
        public async Task RegisterReturnAsync_Should_Calculate_Price_And_Update_Rental()
        {
            // Arrange
            var service = new RentalService(_repoMock.Object, _factory, _pricingOptions);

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
                ReturnMeter = 1150
            };

            // Act
            var price = await service.RegisterReturnAsync(dto);

            // Assert
            Assert.Equal(540m, price);
            _repoMock.Verify(r => r.GetByBookingNumberAsync(booking), Times.Once);
            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Rental>()), Times.Once);

            Assert.NotNull(updatedCaptured);
            Assert.Equal(dto.ReturnMeter, updatedCaptured.ReturnMeter);
            Assert.Equal(decimal.Round(540m, 2), updatedCaptured.Price);
        }

        [Fact]
        public async Task RegisterReturnAsync_Should_Throw_KeyNotFound_When_Rental_Not_Found()
        {
            // Arrange
            var service = new RentalService(_repoMock.Object, _factory, _pricingOptions);

            var booking = Guid.NewGuid().ToString();

            _repoMock.Setup(r => r.GetByBookingNumberAsync(booking)).ReturnsAsync((Rental)null);

            var dto = new ReturnRequestDto
            {
                BookingNumber = booking,
                ReturnMeter = 1100
            };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.RegisterReturnAsync(dto));
            _repoMock.Verify(r => r.GetByBookingNumberAsync(booking), Times.Once);
        }

        [Fact]
        public async Task RegisterReturnAsync_Should_Throw_If_ReturnMeter_Less_Than_PickupMeter()
        {
            // Arrange
            var service = new RentalService(_repoMock.Object, _factory, _pricingOptions);

            var booking = Guid.NewGuid().ToString();
            var existingRental = new Rental
            {
                BookingNumber = booking,
                CarCategory = CarCategory.SmallCar,
                PickupDateTimeUtc = DateTime.UtcNow.AddDays(-1).ToUniversalTime(),
                PickupMeter = 1000
            };

            _repoMock.Setup(r => r.GetByBookingNumberAsync(booking))
                     .ReturnsAsync(existingRental);

            var dto = new ReturnRequestDto
            {
                BookingNumber = booking,
                ReturnMeter = 900 // less than pickup -> invalid
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.RegisterReturnAsync(dto));
            _repoMock.Verify(r => r.GetByBookingNumberAsync(booking), Times.Once);
            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Rental>()), Times.Never);
        }
        
        [Fact]
        public async Task RegisterReturnAsync_Should_Throw_If_Rental_Has_Already_Been_Returned()
        {
            // Arrange
            var service = new RentalService(_repoMock.Object, _factory, _pricingOptions);

            var booking = Guid.NewGuid().ToString();
            var existingRental = new Rental
            {
                BookingNumber = booking,
                CarCategory = CarCategory.SmallCar,
                PickupDateTimeUtc = DateTime.UtcNow.AddDays(-1).ToUniversalTime(),
                ReturnDateTimeUtc = DateTime.UtcNow.ToUniversalTime(),
                PickupMeter = 1000
            };

            _repoMock.Setup(r => r.GetByBookingNumberAsync(booking))
                     .ReturnsAsync(existingRental);

            var dto = new ReturnRequestDto
            {
                BookingNumber = booking,
                ReturnMeter = 900 // less than pickup -> invalid
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.RegisterReturnAsync(dto));
            _repoMock.Verify(r => r.GetByBookingNumberAsync(booking), Times.Once);
            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Rental>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPickupAsync_Should_Preserve_BookingNumber_Generated()
        {
            // Arrange
            var service = new RentalService(_repoMock.Object, _factory, _pricingOptions);

            var dto = new PickupRequestDto
            {
                CustomerSocialSecurityNumber = "19900101-9876",
                CarCategory = CarCategory.Truck,
                PickupMeter = 500
            };

            Rental captured = null;
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Rental>()))
                     .Callback<Rental>(r => captured = r)
                     .Returns(Task.CompletedTask);

            // Act
            await service.RegisterPickupAsync(dto);

            // Assert
            Assert.NotNull(captured);
            Assert.NotNull(captured.BookingNumber);
            Assert.True(Guid.TryParse(captured.BookingNumber, out _));
        }
    }
}

