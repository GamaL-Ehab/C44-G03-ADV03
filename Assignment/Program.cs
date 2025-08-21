namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("1", "Book1", ["Author1", "Author2", "Author3"], new DateTime(2020,5,1), 550);
            //Console.WriteLine(book);
            //string title = BookFunctions.GetTitle(book);
            //Console.WriteLine(title);
            //string authors = BookFunctions.GetAuthors(book);
            //Console.WriteLine(authors);
            //string price = BookFunctions.GetPrice(book);
            //Console.WriteLine(price);


            //BookFunctionDelegate functionDelegate = BookFunctions.GetTitle;
            //BookFunctionDelegate functionDelegate = BookFunctions.GetAuthors;
            //BookFunctionDelegate functionDelegate = BookFunctions.GetPrice;

            Func<Book, string> functionDelegate = BookFunctions.GetTitle;
            //Func<Book, string> functionDelegate = BookFunctions.GetAuthors;
            //Func<Book, string> functionDelegate = BookFunctions.GetPrice;

            //string title = functionDelegate.Invoke(book);
            //functionDelegate += BookFunctions.GetAuthors;
            //string Authors = functionDelegate.Invoke(book);
            //Console.WriteLine(title);
            //Console.WriteLine(Authors);

            List<Book> books = new List<Book>()
            {
                new Book("2", "Book2", ["Auth5", "Auth6"], new DateTime(2022,1,23), 650),
                new Book("3", "Book3", ["Auth1", "Auth3"], new DateTime(2024,6,30), 300),
                new Book("4", "Book4", ["Auth4", "Auth5"], new DateTime(2020,10,1), 580),
                new Book("5", "Book5", ["Auth2", "Auth5"], new DateTime(2021,5,18), 600),
                new Book("6", "Book6", ["Auth1", "Auth6"], new DateTime(2022,3,15), 370),
            };

            LibraryEngine.ProcessBooks(books, functionDelegate);
        }
    }
}
