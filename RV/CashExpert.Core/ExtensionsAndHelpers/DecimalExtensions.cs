namespace System
{
    //Created by Tamerlan Rustambeyli, 5/11/2018 5:45:09 PM
    public static class DecimalExtensions
    {
        public static string ToDecimalString(this decimal value, int decimalPlaces = 2)
        {
            return string.Format("{0:N" + decimalPlaces + "}", value);
        }
    }
}
