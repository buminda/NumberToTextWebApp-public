

namespace NumberToTextWebApp.Services;
using System.Text;
using NumberToTextWebApp.Constants;

public static class Utils
{
    public static string NormaliseInput(string input)
    {
        // Remove whitespaces and commas.
        var normalisedString = input.Trim().Replace(",", "", StringComparison.Ordinal);

        if (normalisedString.Length == 0) throw new FormatException("Input is required.");

        // if negative value is there start with 1.
        int i = 0;
        if (normalisedString[0] == '-') i++;

        bool digitFound = false;
        bool dotFound = false;

        for (; i < normalisedString.Length; i++)
        {
            char c = normalisedString[i];
            //Digits are dots are the only allowed characters.
            if (c >= '0' && c <= '9')
            {
                digitFound = true;
                continue;
            }

            if (c == '.' && !dotFound)
            {
                dotFound = true;
                continue;
            }

            throw new FormatException("Invalid input format.");
        }
        //If digit not found, there there is an issue, but there can be no dots.    
        if (!digitFound) throw new FormatException("Invalid input format.");
        return normalisedString;
    }

    public static bool IsAllNumbers(string numberString)
    {
        for (int i = 0; i < numberString.Length; i++)
        {
            var c = numberString[i];
            //Compare the ascii value to check its a number.
            if (c < '0' || c > '9') return false;
        }
        return true;
    }

    public static int ParseDecimals(string fracPart)
    {
        if (string.IsNullOrEmpty(fracPart)) return 0;
        //Convert character to integer value.
        if (fracPart.Length == 1)
        {
            return (fracPart[0] - '0') * 10;
        }

        if (fracPart.Length == 2)
        {
            return ((fracPart[0] - '0') * 10) + (fracPart[1] - '0');
        }

        return 0;
    }

    public static string ConvertWholeNumberToText(long inputNumber)
    {
        if (inputNumber == 0) return "ZERO";

        var sb = new StringBuilder();

        // Handle scales (thousand, million, billion, trillion)
        foreach (var (value, name) in Constants.ThousandToTrillion)
        {
            if (inputNumber >= value)
            {
                //How many thousands, how many millions etc.
                long fullValuePortions = inputNumber / value;
                inputNumber %= value;
                //Convert that under 1000.
                sb.Append(ConvertUnder1000((int)fullValuePortions));
                sb.Append(' ');
                sb.Append(name);

                if (inputNumber > 0) sb.Append(' ');
            }
        }

        if (inputNumber > 0)
            sb.Append(ConvertUnder1000((int)inputNumber));

        return sb.ToString();
    }

    private static string ConvertUnder1000(int inputNumberLessThanThousand)
    {
        if (inputNumberLessThanThousand == 0) return "ZERO";

        var sb = new StringBuilder();

        int hundreds = inputNumberLessThanThousand / 100;
        int remainder = inputNumberLessThanThousand % 100;

        if (hundreds > 0)
        {
            sb.Append(Constants.OneToNineteen[hundreds]);
            sb.Append(" HUNDRED");

            if (remainder > 0)
                sb.Append(" AND ");
        }

        if (remainder > 0)
            sb.Append(ConvertUnder100(remainder));

        return sb.ToString();
    }

    private static string ConvertUnder100(int inputNumberLessThanHundred)
    {
        if (inputNumberLessThanHundred < 20) return Constants.OneToNineteen[inputNumberLessThanHundred];

        //If 20 or more, it comes here and no of tens always 2 or more.
        int noOfTens = inputNumberLessThanHundred / 10;
        int noOfOnes = inputNumberLessThanHundred % 10;

        if (noOfOnes == 0) return Constants.TwentyToNinety[noOfTens-2];

        return Constants.TwentyToNinety[noOfTens-2] + " " + Constants.OneToNineteen[noOfOnes];
    }
}
