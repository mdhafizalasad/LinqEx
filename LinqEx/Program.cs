using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqEx
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            var customers = new[] {
            new { CustomerID = 1, FirstName = "Kim", LastName =
            "Abercrombie",
            CompanyName = "Alpine Ski House" },
            new { CustomerID = 2, FirstName = "Jeff", LastName =
            "Hay",
            CompanyName = "Coho Winery" },
            new { CustomerID = 3, FirstName = "Charlie", LastName =
            "Herb",
            CompanyName = "Alpine Ski House" },
            new { CustomerID = 4, FirstName = "Chris", LastName =
            "Preston",
            CompanyName = "Trey Research" },
            new { CustomerID = 5, FirstName = "Dave", LastName =
            "Barnett",
            CompanyName = "Wingtip Toys" },
            new { CustomerID = 6, FirstName = "Ann", LastName =
            "Beebe",
            CompanyName = "Coho Winery" },
            new { CustomerID = 7, FirstName = "John", LastName =
            "Kane",
            CompanyName = "Wingtip Toys" },
            new { CustomerID = 8, FirstName = "David", LastName =
            "Simpson",
            CompanyName = "Trey Research" },
            new { CustomerID = 9, FirstName = "Greg", LastName =
            "Chapman",
            CompanyName = "Wingtip Toys" },
            new { CustomerID = 10, FirstName = "Tim", LastName =
            "Litton",
            CompanyName = "Wide World Importers" }
            };*/
            
            var customers = new[] {
            new { CustomerID = 1, FirstName = "Kim", LastName =
            "Abercrombie",
            CompanyName = "Alpine Ski House", Amount=5400 },
            new { CustomerID = 2, FirstName = "Jeff", LastName =
            "Hay",
            CompanyName = "Coho Winery", Amount=5000 },
            new { CustomerID = 3, FirstName = "Charlie", LastName =
            "Herb",
            CompanyName = "Alpine Ski House", Amount=5400 },
            new { CustomerID = 4, FirstName = "Chris", LastName =
            "Preston",
            CompanyName = "Trey Research", Amount=15000 },
            new { CustomerID = 5, FirstName = "Dave", LastName =
            "Barnett",
            CompanyName = "Wingtip Toys", Amount=25000 },
            new { CustomerID = 6, FirstName = "Ann", LastName =
            "Beebe",
            CompanyName = "Coho Winery", Amount=54000 },
            new { CustomerID = 7, FirstName = "John", LastName =
            "Kane",
            CompanyName = "Wingtip Toys", Amount=25000 },
            new { CustomerID = 8, FirstName = "David", LastName =
            "Simpson",
            CompanyName = "Trey Research", Amount=15000 },
            new { CustomerID = 9, FirstName = "Greg", LastName =
            "Chapman",
            CompanyName = "Wingtip Toys", Amount=55000 },
            new { CustomerID = 10, FirstName = "Tim", LastName =
            "Litton",
            CompanyName = "Wide World Importers", Amount=5000 }
            };

            //Linq Query
            //var results = from c in customers
            //              group c by c.CompanyName into g
            //              select new { CompanyName = g.Key, Count = g.Count(), Customer = g };

            //foreach (var item in results)
            //{
            //    Console.WriteLine($"Company: {item.CompanyName}, Count: {item.Count}");
            //    Console.WriteLine("-------------------------------------------------");
            //    Console.WriteLine($"Company: {item.CompanyName}");
            //    Console.WriteLine("-------------------------------------------------");
            //    foreach (var customer in item.Customer)
            //    {
            //        Console.WriteLine($"CustomerID: {customer.CustomerID}, FirstName: {customer.FirstName}, LastName: {customer.LastName}");
            //    }
            //}
            //Linq Method Syntax
            //var results2 = customers.GroupBy(c => c.CompanyName)
            //                        .Select(g => new { CompanyName = g.Key, Count = g.Count(), Customer = g });
            //results2.ToList().ForEach(item =>
            //{
            //    Console.WriteLine($"Company: {item.CompanyName}, Count: {item.Count}");
            //    Console.WriteLine("-------------------------------------------------");
            //    Console.WriteLine($"Company: {item.CompanyName}");
            //    Console.WriteLine("-------------------------------------------------");
            //    item.Customer.ToList().ForEach(customer =>
            //    {
            //        Console.WriteLine($"CustomerID: {customer.CustomerID}, FirstName: {customer.FirstName}, LastName: {customer.LastName}");
            //    });
            //});
            //Console.WriteLine("---------Where---------------");
            //string searchName = "Dave";
            //customers.Where(c => c.FirstName.ToLower().Equals(searchName.ToLower())).ToList().ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));

            /*
            Console.WriteLine("---------Where---------------");
            string searchName = "T";

            var data = customers.Where(c => c.FirstName.ToLower().StartsWith(searchName.ToLower())).ToList();
            if (data.Count > 0) { 
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }
            else {
                Console.WriteLine($"No customer found with first name starting with '{searchName}'"); 
            }

            */

            /*
            Console.WriteLine("---------Where---------------");
            string searchName = "a";

            var data = customers.Where(c => c.FirstName.ToLower().Contains(searchName.ToLower())).ToList();
            if (data.Count > 0) { 
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }
            else {
                Console.WriteLine($"No customer found with first name starting with '{searchName}'"); 
            }

            */

            /*
            Console.WriteLine("---------Where---------------");
            string searchName = "d";

            var data = customers.Where(c => c.FirstName.ToLower().EndsWith(searchName.ToLower())).ToList();
            if (data.Count > 0) { 
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }
            else {
                Console.WriteLine($"No customer found with first name starting with '{searchName}'"); 
            }
            */

            /*
            Console.WriteLine("---------Where---------------");
            string searchName = "d";

            var data = customers.Take(5).ToList();
            if (data.Count > 0) { 
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }
            else {
                Console.WriteLine($"No customer found with first name starting with '{searchName}'"); 
            }

            */

            /*
           Console.WriteLine("---------Where---------------");
            string searchName = "d";

            var data = customers.Skip(5).Take(5).ToList();
            if (data.Count > 0) { 
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }
            else {
                Console.WriteLine($"No customer found with first name starting with '{searchName}'"); 
            }

            */



            /*
            Console.WriteLine("---------Where---------------");
            string searchName = "d";

            var data = customers.OrderBy(c=>c.FirstName).ToList();
            if (data.Count > 0) { 
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }
            else {
                Console.WriteLine($"No customer found with first name starting with '{searchName}'"); 
            }
            */



            /*
            Console.WriteLine("---------Where---------------");
            string searchName = "d";

            var data = customers.OrderBy(c=>c.FirstName).ThenBy(c=>c.CompanyName).ToList();
            if (data.Count > 0) { 
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }
            else {
                Console.WriteLine($"No customer found with first name starting with '{searchName}'"); 
            }

            */


            /**/
            Console.WriteLine("---------Where---------------");
            string searchName = "d";

            var data = customers.OrderByDescending(c=>c.FirstName).ToList();
            if (data.Count > 0) { 
                data.ForEach(c => Console.WriteLine($"CustomerID: {c.CustomerID}, FirstName: {c.FirstName}, LastName: {c.LastName}"));
            }
            else {
                Console.WriteLine($"No customer found with first name starting with '{searchName}'"); 
            }

            //var data2 = customers.Sum(s=> s.Amount);
            var data2 = customers.Where(c=> c.CompanyName.ToLower().Equals("alpine ski house")).Sum(s => s.Amount);
            Console.WriteLine($"Total Amount: {data2}");
            var max= customers.Max(c => c.Amount);
            Console.WriteLine($"Max Amount: {max}");
            var cust = customers.Where(c => c.Amount.Equals(max)).Select(s => s.FirstName + " " + s.LastName).FirstOrDefault();
            Console.WriteLine("\n"+cust);

        }//main
    }//cl
}//ns
