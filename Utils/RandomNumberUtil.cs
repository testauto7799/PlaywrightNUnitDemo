using System;
using System.Collections.Generic;
using System.Text;

namespace PlaywrightNUnitDemo.Utils
{
    public class RandomNumberUtil
    {
        public static int GenerateRandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
    }
}
