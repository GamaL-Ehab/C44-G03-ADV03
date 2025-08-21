using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public delegate bool FilterFunctionDelegate<T>(T x);  

    internal class FilterLists<T>
    {
        public static List<T> FindElements(List<T> elements, FilterFunctionDelegate<T> filterFunction)
        {
            List<T> result = new List<T> ();

            if (elements != null)
            {
                foreach (T element in elements)
                    if(filterFunction.Invoke(element))
                        result.Add (element);
            }

            return result;
        }
    }
}
