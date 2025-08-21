using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class FiltersForList
    {
        public static bool CheckOdd(int number)
        {
            return number % 2 != 0;
        }

        public static bool CheckEven(int number)
        {
            return number % 2 == 0;
        }

        public static bool DivisibleBySeven(int number)
        {
            return number % 7 == 0;
        }

        public static bool DivisibleByNine(int number)
        {
            return number % 9 == 0;
        }

        public static bool CheckLengthByFour(string name)
        {
            return name.Length > 4;
        }
    }
}
