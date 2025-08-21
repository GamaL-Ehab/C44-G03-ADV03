using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
            string authors = null;
            if (B.Authors.Length > 1)
            {
                for (int i = 0; i < B.Authors.Length; i++)
                {
                    authors += B.Authors[i] + ", ";
                }
            }

            return authors ?? B.Authors[0];
        }

        public static string GetPrice(Book B)
        {
            return B.Price.ToString();
        }
    }
}
