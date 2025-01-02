using System;

namespace NorionAdvisor.Utilities
{
    public static class CodeGenerator
    {
        public static string GenerateRandomCode(int length = 6)
        {
            var random = new Random();
            var min = (int)Math.Pow(10, length - 1); // e.g., 100000 for 6 digits
            var max = (int)Math.Pow(10, length) - 1; // e.g., 999999 for 6 digits
            return random.Next(min, max).ToString();
        }
    }
}
