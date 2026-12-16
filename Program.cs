using System;
using System.Collections.Generic;

class Program
{
    static List<string> expenses = new List<string>();
    static List<double> amounts = new List<double>();

    static void Main()
    {
        Console.WriteLine("=== Expense Tracker - By Godwin Moju ===");
        while (true)
        {
            Console.WriteLine("\n1. Add Expense  2. View Expenses  3. Total  4. Exit");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Expense name: ");
                string name = Console.ReadLine();
                Console.Write("Amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                expenses.Add(name);
                amounts.Add(amount);
                Console.WriteLine("Added!");
            }
            else if (choice == "2")
            {
                for (int i = 0; i < expenses.Count; i++)
                    Console.WriteLine($"{expenses[i]} - {amounts[i]} UGX");
            }
            else if (choice == "3")
            {
                double total = 0;
                foreach (double a in amounts) total += a;
                Console.WriteLine($"Total: {total} UGX");
            }
            else if (choice == "4") break;
        }
    }
}
