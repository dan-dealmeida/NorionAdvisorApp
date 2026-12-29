using System;
using System.Security.Cryptography;

namespace NorionAdvisor.Utilities
{
    public static class CodeGenerator
    {
        public static string GenerateRandomCode(int length = 6)
        {
            if (length < 1 || length > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Code length must be between 1 and 9 digits.");
            }

            int min = (int)Math.Pow(10, length - 1);
            int maxExclusive = (int)Math.Pow(10, length);
            return RandomNumberGenerator.GetInt32(min, maxExclusive).ToString();
        }
    }
}
