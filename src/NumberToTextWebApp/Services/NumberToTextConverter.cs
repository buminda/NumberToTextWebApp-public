
using System.Globalization;
using System.Text;
using NumberToTextWebApp.Constants;
using NumberToTextWebApp.Services;

public sealed class NumberToTextConverter
{
     public string ConvertCurrencyToText(string input)
    {
        //1. Validate and normalise input
        var normalized = Utils.NormaliseInput(input);

        //2. If its negative, then remove the first character.
        bool negative = normalized.StartsWith("-", StringComparison.Ordinal);
        if (negative) normalized = normalized[1..];

        //3. Spit with whole part and decimal part
        var parts = normalized.Split('.', 2);
        var wholePart = parts[0];
        var decimalPart = parts.Length == 2 ? parts[1] : "";

        //4. If whole part is empty of has invalid characters , then throw an exception.
        if (wholePart.Length == 0 || !Utils.IsAllNumbers(wholePart)) throw new FormatException("Invalid input format.");
        //5. We shoould allow no decimals and not allow more than 2 decimal places.
        if (decimalPart.Length > 0 && !Utils.IsAllNumbers(decimalPart)) throw new FormatException("Invalid input format.");
        if (decimalPart.Length > 2) throw new FormatException("More than 2 decimal places is not supported.");

        //6. Check the whole part is within allowed range (ignore leading zeros).
        var normalizedWholePart = wholePart.TrimStart('0');
        if (normalizedWholePart.Length == 0)
            normalizedWholePart = "0";

        if(normalizedWholePart.Length > 15) throw new FormatException("Input is too large.");
        long value = long.Parse(normalizedWholePart, CultureInfo.InvariantCulture);
        if (value > Constants.MaxWholeValueAllowed) throw new ArgumentOutOfRangeException(nameof(input), "Value is too large.");

        //7. Conver decimal to integer value.
        int decimals = Utils.ParseDecimals(decimalPart);

        //8. Convert to text.
        var sb = new StringBuilder();

        if (negative && (value != 0 || decimals != 0))
            sb.Append("MINUS ");

        sb.Append(Utils.ConvertWholeNumberToText(value));
        sb.Append(value == 1 ? " DOLLAR" : " DOLLARS");

        sb.Append(" AND ");

        sb.Append(Utils.ConvertWholeNumberToText(decimals));
        sb.Append(decimals == 1 ? " CENT" : " CENTS");

        return sb.ToString();
    }

    
}
