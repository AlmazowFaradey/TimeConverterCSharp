using FluentAssertions;

namespace TimeConverterCSharp.Tests
{
    public class ConverterTests
    {
        private readonly IConverter _converter = new Converter();

        // ========== Тесты для IsValidDateTime ==========

        [Theory]
        [InlineData(2026, 11, 29, 12, 30, 45, true)]   // Корректная дата
        [InlineData(1900, 1, 1, 0, 0, 0, true)]        // Минимальный год
        [InlineData(9999, 12, 31, 23, 59, 59, true)]   // Максимальный год
        [InlineData(1899, 12, 31, 23, 59, 59, false)]  // Год меньше 1900
        [InlineData(10000, 1, 1, 0, 0, 0, false)]      // Год больше 9999
        [InlineData(2026, 0, 1, 0, 0, 0, false)]       // Месяц 0
        [InlineData(2026, 13, 1, 0, 0, 0, false)]      // Месяц 13
        [InlineData(2026, 2, 30, 0, 0, 0, false)]      // Несуществующий день (30 февраля)
        [InlineData(2024, 2, 29, 0, 0, 0, true)]       // Високосный год
        [InlineData(2025, 2, 29, 0, 0, 0, false)]      // Невисокосный год
        [InlineData(2026, 1, 1, -1, 0, 0, false)]      // Часы < 0
        [InlineData(2026, 1, 1, 24, 0, 0, false)]      // Часы > 23
        [InlineData(2026, 1, 1, 0, -1, 0, false)]      // Минуты < 0
        [InlineData(2026, 1, 1, 0, 60, 0, false)]      // Минуты > 59
        [InlineData(2026, 1, 1, 0, 0, -1, false)]      // Секунды < 0
        [InlineData(2026, 1, 1, 0, 0, 60, false)]      // Секунды > 59
        public void IsValidDateTime_ShouldReturnExpectedResult(
            int year, int month, int day, int hours, int minutes, int seconds, bool expected)
        {
            // Act
            var result = _converter.IsValidDateTime(year, month, day, hours, minutes, seconds);

            // Assert
            result.Should().Be(expected);
        }

        // ========== Тесты для CurrentDateTime ==========

        [Fact]
        public void CurrentDateTime_ShouldFormatDateCorrectly()
        {
            // Arrange
            int year = 2026, month = 11, day = 29;
            int hours = 9, minutes = 5, seconds = 3;

            // Act
            var result = _converter.CurrentDateTime(year, month, day, hours, minutes, seconds);

            // Assert
            result.Should().Be("29.11.2026 09:05:03");
        }

        [Fact]
        public void CurrentDateTime_ShouldPadSingleDigitsWithZeros()
        {
            // Arrange
            int year = 2026, month = 1, day = 1;
            int hours = 0, minutes = 0, seconds = 0;

            // Act
            var result = _converter.CurrentDateTime(year, month, day, hours, minutes, seconds);

            // Assert
            result.Should().Be("01.01.2026 00:00:00");
        }

        // ========== Тесты для FormatRelative ==========

        [Fact]
        public void FormatRelative_WhenTargetIsNow_ShouldReturnSehchas()
        {
            // Arrange
            var target = DateTime.Now;

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().Be("сейчас");
        }

        [Fact]
        public void FormatRelative_WhenTargetInFuture_ShouldReturnFutureMessage()
        {
            // Arrange
            var target = DateTime.Now.AddMinutes(5);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().StartWith("будет через");
        }

        [Fact]
        public void FormatRelative_WhenTargetInPast_ShouldReturnPastMessage()
        {
            // Arrange
            var target = DateTime.Now.AddMinutes(-5);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().StartWith("было");
        }

        [Theory]
        [InlineData(1, "год")]
        [InlineData(2, "года")]
        [InlineData(5, "лет")]
        [InlineData(11, "лет")]
        [InlineData(21, "год")]
        [InlineData(22, "года")]
        [InlineData(25, "лет")]
        public void FormatRelative_ShouldUseCorrectPluralForYears(int years, string expectedWord)
        {
            // Arrange
            var target = DateTime.Now.AddYears(-years);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().Contain(expectedWord);
        }

        [Theory]
        [InlineData(1, "месяц")]
        [InlineData(2, "месяца")]
        [InlineData(5, "месяцев")]
        [InlineData(11, "месяцев")]
        [InlineData(21, "месяц")]
        public void FormatRelative_ShouldUseCorrectPluralForMonths(int months, string expectedWord)
        {
            // Arrange
            var target = DateTime.Now.AddMonths(-months);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().Contain(expectedWord);
        }

        [Theory]
        [InlineData(1, "день")]
        [InlineData(2, "дня")]
        [InlineData(5, "дней")]
        [InlineData(11, "дней")]
        [InlineData(21, "день")]
        public void FormatRelative_ShouldUseCorrectPluralForDays(int days, string expectedWord)
        {
            // Arrange
            var target = DateTime.Now.AddDays(-days);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().Contain(expectedWord);
        }

        [Theory]
        [InlineData(1, "час")]
        [InlineData(2, "часа")]
        [InlineData(5, "часов")]
        [InlineData(11, "часов")]
        [InlineData(21, "час")]
        public void FormatRelative_ShouldUseCorrectPluralForHours(int hours, string expectedWord)
        {
            // Arrange
            var target = DateTime.Now.AddHours(-hours);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().Contain(expectedWord);
        }

        [Theory]
        [InlineData(1, "минута")]
        [InlineData(2, "минуты")]
        [InlineData(5, "минут")]
        [InlineData(11, "минут")]
        [InlineData(21, "минута")]
        public void FormatRelative_ShouldUseCorrectPluralForMinutes(int minutes, string expectedWord)
        {
            // Arrange
            var target = DateTime.Now.AddMinutes(-minutes);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().Contain(expectedWord);
        }

        [Theory]
        [InlineData(1, "секунда")]
        [InlineData(2, "секунды")]
        [InlineData(5, "секунд")]
        [InlineData(11, "секунд")]
        [InlineData(21, "секунда")]
        public void FormatRelative_ShouldUseCorrectPluralForSeconds(int seconds, string expectedWord)
        {
            // Arrange
            var target = DateTime.Now.AddSeconds(-seconds);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().Contain(expectedWord);
        }

        [Fact]
        public void FormatRelative_ShouldCombineMultipleUnits()
        {
            // Arrange
            var target = DateTime.Now
                .AddYears(-1)
                .AddMonths(-2)
                .AddDays(-3)
                .AddHours(-4)
                .AddMinutes(-5)
                .AddSeconds(-6);

            // Act
            var result = _converter.FormatRelative(ref target);

            // Assert
            result.Should().Contain("год").And.Contain("месяца").And.Contain("дня")
                  .And.Contain("часа").And.Contain("минуты").And.Contain("секунды");
        }
    }
}
