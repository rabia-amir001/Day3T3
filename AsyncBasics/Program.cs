using System;
using System.Threading.Tasks;

namespace AsyncBasics
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine($"Start Time : {DateTime.Now:HH:mm:ss}");
            Console.WriteLine();

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Fetching User Data...");
            string user = await FetchUserDataAsync();
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] User Data Received: {user}");
            Console.WriteLine();

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Fetching Order Data...");
            string order = await FetchOrderDataAsync();
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Order Data Received: {order}");
            Console.WriteLine();

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Fetching Payment Status...");
            string payment = await FetchPaymentStatusAsync();
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Payment Status Received: {payment}");
            Console.WriteLine();

            Console.WriteLine($"End Time : {DateTime.Now:HH:mm:ss}");
        }

        static async Task<string> FetchUserDataAsync()
        {
            await Task.Delay(2000); // 2 seconds
            return "{Name : Ali}";
        }

        static async Task<string> FetchOrderDataAsync()
        {
            await Task.Delay(3000); // 3 seconds
            return "{OrderId : 4521}";
        }

        static async Task<string> FetchPaymentStatusAsync()
        {
            await Task.Delay(1000); // 1 second
            return "{Status : Paid}";
        }
    }
}