using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    //public delegate bool SortingTypeFunctionDelegate(int x, int y);
    public delegate bool SortingTypeFunctionDelegate<T>(T x, T y);

    internal class SortingAlgorithms<T>
    {
        public static void BubbleSort(T[] arr, SortingTypeFunctionDelegate<T> functionDelegate)
        {
            if (arr?.Length > 0)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    for (int j = 0; j < arr.Length - i - 1; j++)
                    {
                        if (functionDelegate.Invoke(arr[j] , arr[j + 1]))
                            Swap(ref arr[j], ref arr[j + 1]);
                    }
                }
            }
        }

        private static void Swap(ref T X, ref T Y)
        {
            T temp = X;
            X = Y;
            Y = temp;
        }
    }
}
