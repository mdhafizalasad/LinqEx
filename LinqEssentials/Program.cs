using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqEssentials
{

    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public int Amount { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var customers = new Customer[]
{
    new Customer { CustomerID = 1, FirstName = "Kim", LastName = "Abercrombie", CompanyName = "Alpine Ski House", Amount = 5400 },
    new Customer { CustomerID = 2, FirstName = "Jeff", LastName = "Hay", CompanyName = "Coho Winery", Amount = 5000 },
    new Customer { CustomerID = 3, FirstName = "Charlie", LastName = "Herb", CompanyName = "Alpine Ski House", Amount = 5400 },
    new Customer { CustomerID = 4, FirstName = "Chris", LastName = "Preston", CompanyName = "Trey Research", Amount = 15000 },
    new Customer { CustomerID = 5, FirstName = "Dave", LastName = "Barnett", CompanyName = "Wingtip Toys", Amount = 25000 },
    new Customer { CustomerID = 6, FirstName = "Ann", LastName = "Beebe", CompanyName = "Coho Winery", Amount = 54000 },
    new Customer { CustomerID = 7, FirstName = "John", LastName = "Kane", CompanyName = "Wingtip Toys", Amount = 25000 },
    new Customer { CustomerID = 8, FirstName = "David", LastName = "Simpson", CompanyName = "Trey Research", Amount = 15000 },
    new Customer { CustomerID = 9, FirstName = "Greg", LastName = "Chapman", CompanyName = "Wingtip Toys", Amount = 55000 },
    new Customer { CustomerID = 10, FirstName = "Tim", LastName = "Litton", CompanyName = "Wide World Importers", Amount = 5000 }
};

            Console.WriteLine("--------- Where with Class Type ---------------");
            

            var data = customers.OrderByDescending(c => c.FirstName).ToList();
            if (data.Count > 0)
            {
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }

            var data2 = customers.Where(c => c.CompanyName.ToLower().Equals("alpine ski house")).Sum(s => s.Amount);
            Console.WriteLine($"Total Amount: {data2}");

            var max = customers.Max(c => c.Amount);
            Console.WriteLine($"Max Amount: {max}");

            var cust = customers.Where(c => c.Amount.Equals(max)).Select(s => s.FirstName + " " + s.LastName).FirstOrDefault();
            Console.WriteLine("\nMax Amount Owner: " + cust);

            Console.ReadLine();

        }

    }
}
