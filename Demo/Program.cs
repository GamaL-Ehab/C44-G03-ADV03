namespace Demo
{
    internal class Program
    {
        // Delegate (pointer to function).
        // Can Reference one or more methods.
        // Method must have the same signature as Delegate.

        public delegate int StringFunctionsDelegate(string s);

        static void Main(string[] args)
        {
            #region Example 01
            //StringFunctionsDelegate stringFunctionsDelegate;

            ////stringFunctionsDelegate = new StringFunctionsDelegate(StringFunctions.GetCountOfLowerCaseChars);
            //stringFunctionsDelegate = StringFunctions.GetCountOfLowerCaseChars;
            //stringFunctionsDelegate += StringFunctions.GetCountOfUpperCaseChars;

            ////int result = stringFunctionsDelegate.Invoke("ABCdefgh");
            //int result = stringFunctionsDelegate("ABCdefgh");
            //Console.WriteLine(result);
            #endregion

            #region Example 02
            //int[] numbers = [7, 8, 1, 5, 6, 2, 4, 9, 6];

            //SortingTypeFunctionDelegate<int> functionDelegate = SortingTypes.SortAsc;
            //SortingAlgorithms<int>.BubbleSort(numbers, functionDelegate);

            //foreach (int num in numbers)
            //    Console.WriteLine(num);
            #endregion

            #region Example 02 with Generics
            //string[] names = ["Omar", "Amr", "Ali", "Ahmed", "Salma", "Ibrahim"];

            ////SortingTypeFunctionDelegate<int> functionDelegate = SortingTypes.SortAsc;
            //SortingAlgorithms<string>.BubbleSort(names, SortingTypes.SortDesc);

            //foreach (string name in names)
            //    Console.WriteLine(name);
            #endregion

            #region Example 03
            //////List<int> numbers = Enumerable.Range(1, 100).ToList();

            //////List<int> oddNumbers = FilterLists<int>.FindElements(numbers, FiltersForList.DivisibleBySeven);

            //////foreach (int num in oddNumbers)
            //////    Console.Write($"{num}, ");


            //List<string> names = ["Omar", "Amr", "Ali", "Ahmed", "Salma", "Ibrahim", "Yasser"];

            //List<string> resultNames = FilterLists<string>.FindElements(names, FiltersForList.CheckLengthByFour);

            //foreach (string name in resultNames)
            //    Console.Write($"{name}, ");
            #endregion

            #region Built-In Delegates
            // Predicate

            // Func

            // Action
            #endregion
        }
    }
}
