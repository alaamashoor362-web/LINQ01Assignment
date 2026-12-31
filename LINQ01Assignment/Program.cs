using LINQ01Assignment.DataSources;
using static LINQ01Assignment.DataSources.Source;

namespace LINQ01Assignment
{
	internal class Program
	{
		static void Main()
		{
			#region Question 01
			Console.WriteLine("Question 01");

			var result01 = ProductList.Where(P => P.Category == "Seafood");

			foreach (var item in result01)
			{
				Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
			}
			#endregion

			#region Question 02
			Console.WriteLine("\nQuestion 02");

			var result02 = ProductList.Select(P => P.ProductName);

			foreach (var item in result02)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 03
			Console.WriteLine("\nQuestion 03");

			var result03 = ProductList.OrderBy(P => P.UnitPrice);

			foreach (var item in result03)
			{
				Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
			}
			#endregion

			#region Question 04
			Console.WriteLine("\nQuestion 04");

			var result04 = ProductList.Where(P => P.UnitPrice >= 10 && P.UnitPrice <= 30);

			foreach (var item in result04)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 05
			Console.WriteLine("\nQuestion 05");

			var result05 = ProductList.Where(P => P.UnitsInStock > 0 && P.Category == "Spices & Condiments");

			foreach (var item in result05)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 06
			Console.WriteLine("\nQuestion 06");

			var result06 = ProductList.Select(P => new
			{
				Name = P.ProductName,
				Price = P.UnitPrice,
				StockStatus = P.UnitsInStock > 0 ? "Available" : "Out of Stock"
			});

			foreach (var item in result06)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 07
			Console.WriteLine("\nQuestion 07");

			var result07 = ProductList.Select((P, I) => $"{I + 1}. {P.ProductName}");

			foreach (var item in result07)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 08
			Console.WriteLine("\nQuestion 08");

			var result08 = ProductList.OrderBy(P => P.Category)
									  .ThenByDescending(P => P.UnitPrice);

			foreach (var item in result08)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 09
			Console.WriteLine("\nQuestion 09");

			var result09 = ProductList.Where(P => P.Category == "Beverages")
									  .OrderByDescending(P => P.UnitsInStock);

			foreach (var item in result09)
			{
				Console.WriteLine($"{item.ProductName} - {item.UnitsInStock}");
			}
			#endregion

			#region Question 10
			Console.WriteLine("\nQuestion 10");

			var result10 = from C in CustomerList
						   from O in C.Orders
						   where O.OrderDate.Year >= 1997
						   select new { C.CustomerID, O.OrderDate };

			foreach (var item in result10)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 11
			Console.WriteLine("\nQuestion 11");

			var result11 = ProductList.Select((P, I) => new { Position = I + 1, P.ProductName });

			foreach (var item in result11)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 12
			Console.WriteLine("\nQuestion 12");

			string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

			var result12 = Arr.OrderBy(W => W.Length)
							  .ThenBy(W => W, StringComparer.OrdinalIgnoreCase);

			foreach (var item in result12)
			{
				Console.WriteLine(item);
			}
			#endregion

			#region Question 13
			Console.WriteLine("\nQuestion 13");

			string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

			var result13 = digits.Where(D => D[1] == 'i')
								 .Reverse();

			foreach (var item in result13)
			{
				Console.WriteLine(item);
			}
			#endregion
		}
	}
}
