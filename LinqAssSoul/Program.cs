using System.ComponentModel.DataAnnotations;
using System.Runtime.Intrinsics.Arm;
using System.Threading;
using static DemoG01.Data.ListGenerator;

namespace LinqAssSoul
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Restriction Operators

            // 1. Find all products that are out of stock (UnitsInStock <= 0)
            //var productsOutStock = ProductList?.Where(p => p.UnitsInStock <= 0);
            //Console.WriteLine(string.Join("\n", productsOutStock));

            // 2. Find all products that are in stock and cost more than 3.00 per unit
            //var productsInStock = ProductList?.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);
            //Console.WriteLine(string.Join("\n", productsInStock));

            // 3. Returns digits whose name is shorter than their value (index)
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var res = Arr?.Where((n,i) => n.Length < i );
            //Console.WriteLine(string.Join("\n", res));

            #endregion

            #region Q2 - Ordering Operators

            // 1. Sort a list of products by name
            //var res = ProductList?.OrderBy(p => p.ProductName);
            //Console.WriteLine(String.Join("\n" , res));

            // 2. Case-insensitive sort of words in an array
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //Array.Sort(Arr , StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine(String.Join("\n" , Arr));

            // 3. Sort a list of products by units in stock from highest to lowest
            //var res = ProductList?.OrderByDescending(p => p.UnitsInStock);

            // 4. Sort a list of digits first by length, then alphabetically
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var res = Arr.OrderBy(s => s.Length).ThenBy(s => s);

            // 5. Sort first by word length and then by a case-insensitive alphabetical order
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res = Arr.OrderBy(s => s.Length).ThenBy(s => s , StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine(String.Join("\n" , res));

            // 6. Sort a list of products first by category, then by unit price descending
            //var res = ProductList?.OrderBy(p=>p.Category).ThenByDescending(p=>p.UnitPrice);
            //Console.WriteLine(String.Join("\n" , res));

            // 7. Sort first by word length, then by case-insensitive descending order
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res = Arr.OrderBy(s => s.Length).ThenByDescending(s => s , StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine(String.Join("\n" , res));

            // 8. Create a list of all digits whose second letter is 'i' reversed from original order
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var res = Arr.Where((s, i) => s.Length >= 2 && s[1] == 'i').Reverse();
            //Console.WriteLine(String.Join("\n" , res));

            #endregion

            #region Q3 - Transformation Operators

            // 1. Return a sequence of just the names of products
            //var res = ProductList?.Select(P => P.ProductName);
            //Console.WriteLine(String.Join("\n" , res));

            // 2. Produce a sequence with uppercase and lowercase versions of words (Anonymous Types)
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var res= words.Select(w => new {Upper = w.ToUpper(), Lower = w.ToLower() });
            //Console.WriteLine(String.Join("\n" , res));

            // 3. Produce a sequence containing some properties of Products, renaming UnitPrice to Price
            //var res  = ProductList?.Select(p => new {
            //    p.ProductName,
            //    p.Category,
            //    Price = p.UnitPrice});
            //Console.WriteLine(String.Join("\n" , res));

            // 4. Determine if value of int in array matches its position
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = Arr.Select((n, i) => n == i);
            //Console.WriteLine(String.Join("\n" , res));

            // 5. Returns all pairs of numbers from both arrays where numbersA < numbersB
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var pairs = numbersA
            //    .SelectMany(a => numbersB, (a, b) => new { A = a, B = b })  
            //    .Where(pair => pair.A < pair.B)
            //    .Select(p => $"{p.A} is Less Than {p.B}");
            //Console.WriteLine(String.Join("\n" , pairs));

            // 6. Select all orders where the order total is less than 500.00
            //var res = CustomerList?.SelectMany(c => c.Orders).Where(o => o.Total < 500);
            //Console.WriteLine(String.Join("\n" , res));

            // 7. Select all orders where the order was made in 1998 or later
            //var res = CustomerList?.SelectMany(c => c.Orders) .Where(o => o.OrderDate.Year >= 1998);
            //Console.WriteLine(String.Join("\n", res));

            #endregion
        }
    }
}
