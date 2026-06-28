using System;
using TollFeeCalculator;
using Xunit;

namespace TollFeeCalculator.Tests
{
    public class TollCalculatorTests
    {
        [Fact]
        public void GetTollFee_ReturnsZero_WhenVehicleIsNull()
        {
            var calculator = new TollCalculator();
            var fee = calculator.GetTollFee(null, Array.Empty<DateTime>());
            Assert.Equal(0, fee);
        }

        [Fact]
        public void GetTollFee_ReturnsZero_ForTollFreeMotorbike()
        {
            var calculator = new TollCalculator();
            var vehicle = new Motorbike("ABC123");
            var dates = new[] { new DateTime(2026, 6, 26, 8, 0, 0) };

            var fee = calculator.GetTollFee(vehicle, dates);

            Assert.Equal(0, fee);
        }

        [Fact]
        public void GetTollFee_ReturnsCorrectFee_ForCarWithinSingleHour()
        {
            var calculator = new TollCalculator();
            var vehicle = new Car("XYZ789");
            var dates = new[]
            {
                new DateTime(2026, 6, 26, 6, 10, 0),
                new DateTime(2026, 6, 26, 6, 45, 0)
            };

            var fee = calculator.GetTollFee(vehicle, dates);

            Assert.Equal(13, fee);
        }

        [Fact]
        public void GetTollFee_CapsDailyFeeAtSixty()
        {
            var calculator = new TollCalculator();
            var vehicle = new Car("XYZ789");
            var dates = new[]
            {
                new DateTime(2026, 6, 26, 6, 0, 0),
                new DateTime(2026, 6, 26, 7, 0, 0),
                new DateTime(2026, 6, 26, 8, 0, 0),
                new DateTime(2026, 6, 26, 9, 0, 0),
                new DateTime(2026, 6, 26, 10, 0, 0),
                new DateTime(2026, 6, 26, 11, 0, 0)
            };

            var fee = calculator.GetTollFee(vehicle, dates);

            Assert.Equal(60, fee);
        }
    }
}
