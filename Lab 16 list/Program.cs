using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_16_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> cart = new List<string>();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n1. Add item\n2. Remove item\n3. View cart\n4. Clear cart\n5. Exit");
                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter item name: ");
                        cart.Add(Console.ReadLine());
                        break;
                    case "2":
                        Console.Write("Enter item to remove: ");
                        string remove = Console.ReadLine();
                        cart.Remove(remove);
                        break;
                    case "3":
                        Console.WriteLine("Cart Contents:");

                        foreach (string item in cart)
                            Console.WriteLine(item);
                        break;
                    case "4":
                        cart.Clear();
                        Console.WriteLine("Cart cleared.");
                        break;
                    case "5":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
        }
    }








