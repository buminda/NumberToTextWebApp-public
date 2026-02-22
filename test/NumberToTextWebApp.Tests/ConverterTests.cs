using Xunit;

public class ConverterTests
{
    private readonly NumberToTextConverter _c = new();

    [Theory]
    [InlineData("123.45", "ONE HUNDRED AND TWENTY THREE DOLLARS AND FORTY FIVE CENTS")]
    [InlineData("0", "ZERO DOLLARS AND ZERO CENTS")]
    [InlineData("1", "ONE DOLLAR AND ZERO CENTS")]
    [InlineData("0000000000000001", "ONE DOLLAR AND ZERO CENTS")]
    [InlineData("2", "TWO DOLLARS AND ZERO CENTS")]
    [InlineData("1.01", "ONE DOLLAR AND ONE CENT")]
    [InlineData("1.1", "ONE DOLLAR AND TEN CENTS")]
    [InlineData("10.10", "TEN DOLLARS AND TEN CENTS")]
    [InlineData("20.00", "TWENTY DOLLARS AND ZERO CENTS")]
    [InlineData("21.00", "TWENTY ONE DOLLARS AND ZERO CENTS")]
    [InlineData("105.00", "ONE HUNDRED AND FIVE DOLLARS AND ZERO CENTS")]
    [InlineData("1000.00", "ONE THOUSAND DOLLARS AND ZERO CENTS")]
    [InlineData("1001.00", "ONE THOUSAND ONE DOLLARS AND ZERO CENTS")]
    [InlineData("1010.00", "ONE THOUSAND TEN DOLLARS AND ZERO CENTS")]
    [InlineData("1100.00", "ONE THOUSAND ONE HUNDRED DOLLARS AND ZERO CENTS")]
    [InlineData("1111.11", "ONE THOUSAND ONE HUNDRED AND ELEVEN DOLLARS AND ELEVEN CENTS")]
    [InlineData("1,234,567.89", "ONE MILLION TWO HUNDRED AND THIRTY FOUR THOUSAND FIVE HUNDRED AND SIXTY SEVEN DOLLARS AND EIGHTY NINE CENTS")]
    [InlineData("-12.34", "MINUS TWELVE DOLLARS AND THIRTY FOUR CENTS")]
    public void Converts_Currency_Strings(string input, string expected)
    {
        Assert.Equal(expected, _c.ConvertCurrencyToText(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("12.345")]
    [InlineData("12..34")]
    [InlineData("--1")]
    public void Rejects_Invalid_Formats(string input)
    {
        Assert.Throws<FormatException>(() => _c.ConvertCurrencyToText(input));
    }
}
