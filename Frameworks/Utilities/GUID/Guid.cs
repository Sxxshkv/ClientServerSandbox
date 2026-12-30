using System.Text.RegularExpressions;

namespace Guid
{
    public static class Guid
    {
        public static string Generate()
        {
            return System
               .Guid
               .NewGuid()
               .ToString()
               .ToLower()
               .Replace("-", "");
        }

        public static bool Validate(string guidStr)
        {
            if (guidStr == null)
            {
                return false;
            }

            if (guidStr.Length != 32)
            {
                return false;
            }

            bool hasNonAvailableSymbols = Regex.IsMatch(guidStr, "[^0-9a-fA-F]");

            if (hasNonAvailableSymbols)
            {
                return false;
            }

            return true;
        }
    }
}
