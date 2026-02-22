namespace NumberToTextWebApp.Constants;
public static class Constants
{
    public const long MaxWholeValueAllowed = 999_999_999_999_999; 

    public static readonly string[] OneToNineteen =
    {
        "ZERO","ONE","TWO","THREE","FOUR","FIVE","SIX","SEVEN","EIGHT","NINE","TEN","ELEVEN","TWELVE","THIRTEEN","FOURTEEN","FIFTEEN","SIXTEEN","SEVENTEEN","EIGHTEEN","NINETEEN"
    };

    public static readonly string[] TwentyToNinety =
    {
        "TWENTY","THIRTY","FORTY","FIFTY","SIXTY","SEVENTY","EIGHTY","NINETY"
    };

    public static readonly (long Value, string Name)[] ThousandToTrillion =
    {
        (1_000_000_000_000, "TRILLION"), (1_000_000_000, "BILLION"), (1_000_000, "MILLION"),(1_000, "THOUSAND")
    };
}
