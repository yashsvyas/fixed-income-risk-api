using FixedIncome.Core.Pricing;
using FluentAssertions;

namespace FixedIncome.Core.Tests;

public class BondPricerTests
{
    [Fact]
    public void CalculatePrice_ReturnsZero_WhenNotImplemented()
    {
        // Arrange
        var pricer = new BondPricer();

        // Act
        var result = pricer.CalculatePrice();

        // Assert
        result.Should().Be(0.0);
    }
}
