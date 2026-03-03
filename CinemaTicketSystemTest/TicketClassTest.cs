using CinemaTicketSystem;
namespace CinemaTicketSystemTest
{
    public class TicketClassTest
    {
        [Fact]
        public void CalculatePrice_RegularTicketNoDiscounts_ReturnBasePrice()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 26,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_ÑhildTicketUpTo6YearsOld_ReturnPriceForChildUnder6YearsOld()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 1,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal expectedPrice = 0;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age0_ReturnZero()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 0,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal expectedPrice = 0;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age120_PensionerDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 120,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.5m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_AgeNegative_ArgumentOutOfRangeException()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = -1,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            Assert.Throws<ArgumentOutOfRangeException>(() => calc.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_Age121_ArgumentOutOfRangeException()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 121,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            Assert.Throws<ArgumentOutOfRangeException>(() => calc.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_ChildTicket6To17Years_40PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 10,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.6m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Student18To25Years_20PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 20,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.8m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Pensioner65Plus_50PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 70,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.5m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_VipTicket_DoublePrice()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 26,
                IsStudent = false,
                IsVip = true,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 2;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_WednesdayDiscount_30PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 26,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.7m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_MorningDiscountBefore12_15PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 26,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(10, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.85m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_MultipleDiscounts_MaximumDiscountOnly()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 70,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(10, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal pensionerDiscount = 0.5m;
            decimal expectedPrice = basePrice * pensionerDiscount;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_VipWithDiscounts_DiscountThenDouble()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 70,
                IsStudent = false,
                IsVip = true,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal pensionerDiscount = 0.5m;
            decimal priceAfterDiscount = basePrice * pensionerDiscount;
            decimal expectedPrice = priceAfterDiscount * 2;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age5_ReturnZeroPrice()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 5,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal expectedPrice = 0;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age6_40PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 6,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.6m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age17_40PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 17,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.6m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age18Student_20PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 18,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.8m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age25Student_20PercentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 25,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.8m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age26Student_NotStudentDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 26,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age64_NotPensionerDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 64,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_Age65_PensionerDiscount()
        {
            var calc = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 65,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(13, 0, 0)
            };
            decimal result = calc.CalculatePrice(request);
            decimal basePrice = 300;
            decimal expectedPrice = basePrice * 0.5m;
            Assert.Equal(expectedPrice, result);
        }

        [Fact]
        public void CalculatePrice_NullRequest_ArgumentNullException()
        {
            var calc = new TicketPriceCalculator();
            Assert.Throws<ArgumentNullException>(() => calc.CalculatePrice(null));
        }
    }
}