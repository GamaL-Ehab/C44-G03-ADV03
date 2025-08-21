using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public delegate string BookFunctionDelegate(Book B);

    public class LibraryEngine
    {
        //public static void ProcessBooks(List<Book> blist, BookFunctionDelegate fptr)
        //{
        //    if (blist is not null)
        //    {
        //        foreach (Book B in blist)
        //        {
        //            Console.WriteLine(fptr(B));
        //        }
        //    }
        //}

        public static void ProcessBooks(List<Book> blist, Func<Book, string> fptr)
        {
            if (blist is not null)
            {
                foreach (Book B in blist)
                {
                    Console.WriteLine(fptr(B));
                }
            }
        }
    }
}
