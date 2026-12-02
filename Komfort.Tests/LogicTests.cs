using System;
using Komfort.App.Data;
using Komfort.RawMaterial;
using Xunit;

namespace Komfort.Tests
{
    internal class FakeCatalog : IMaterialCatalog
    {
        public double? GetProductTypeCoefficient(int productTypeId)
        {
            if (productTypeId == 1) { return 3.5; }
            if (productTypeId == 2) { return 5.6; }
            return null;
        }

        public double? GetMaterialLossPercent(int materialTypeId)
        {
            if (materialTypeId == 1) { return 0.008; }
            if (materialTypeId == 2) { return 0.007; }
            return null;
        }
    }

    public class RawMaterialCalculatorTests
    {
        private readonly RawMaterialCalculator calculator = new RawMaterialCalculator(new FakeCatalog());

        [Fact]
        public void RegularCalculation()
        {
            // 2 * 3 * 3.5 * 10 * 1.008 = 211.68 -> 212
            Assert.Equal(212, calculator.CalculateRawMaterialAmount(1, 1, 10, 2, 3));
        }

        [Fact]
        public void FractionalParameters()
        {
            // 1.5 * 2.5 * 5.6 * 4 * 1.007 = 84.588 -> 85
            Assert.Equal(85, calculator.CalculateRawMaterialAmount(2, 2, 4, 1.5, 2.5));
        }

        [Fact]
        public void UnknownTypesReturnMinusOne()
        {
            Assert.Equal(-1, calculator.CalculateRawMaterialAmount(99, 1, 10, 2, 3));
            Assert.Equal(-1, calculator.CalculateRawMaterialAmount(1, 99, 10, 2, 3));
        }

        [Theory]
        [InlineData(0, 2, 3)]
        [InlineData(-5, 2, 3)]
        [InlineData(10, 0, 3)]
        [InlineData(10, 2, -3)]
        [InlineData(10, double.NaN, 3)]
        [InlineData(10, 2, double.PositiveInfinity)]
        public void InvalidInputReturnsMinusOne(int quantity, double first, double second)
        {
            Assert.Equal(-1, calculator.CalculateRawMaterialAmount(1, 1, quantity, first, second));
        }
    }

    public class ManufacturingTimeTests
    {
        [Fact]
        public void SumIsRoundedUp()
        {
            Assert.Equal(1, ManufacturingTimeCalculator.Calculate(new[] { 0.5, 0.3 }));
            Assert.Equal(3, ManufacturingTimeCalculator.Calculate(new[] { 1.0, 2.0 }));
        }

        [Fact]
        public void NoWorkshopsGivesZero()
        {
            Assert.Equal(0, ManufacturingTimeCalculator.Calculate(Array.Empty<double>()));
        }
    }

    public class ProductValidatorTests
    {
        [Theory]
        [InlineData("12350,5", true)]
        [InlineData("0", true)]
        [InlineData("-1", false)]
        [InlineData("1.234", false)]
        [InlineData("abc", false)]
        [InlineData("", false)]
        [InlineData("1e5", false)]
        public void PriceValidation(string text, bool expected)
        {
            Assert.Equal(expected, ProductValidator.TryParsePrice(text, out _, out _));
        }

        [Fact]
        public void ArticleAndNameValidation()
        {
            Assert.True(ProductValidator.TryParseArticle(" 123 ", out long article, out _));
            Assert.Equal(123, article);
            Assert.False(ProductValidator.TryParseArticle("12a", out _, out _));
            Assert.False(ProductValidator.TryParseName("   ", out _, out _));
        }
    }
}
