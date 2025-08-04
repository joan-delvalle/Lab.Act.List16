using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> cart = new List<string>();
                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n Shopping Cart Menu ");
                    Console.WriteLine("1. Add item");
                    Console.WriteLine("2. Remove item");
                    Console.WriteLine("3. View cart");
                    Console.WriteLine("4. Clear cart");
                    Console.WriteLine("5. Exit");
                    Console.Write("Choose an option (1-5): ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1": 
                            Console.Write("Enter product name to add: ");
                            string addItem = Console.ReadLine();
                            cart.Add(addItem);
                            Console.WriteLine($" '{addItem}' added to cart.");
                            break;

                        case "2": 
                            Console.Write("Enter product name to remove: ");
                            string removeItem = Console.ReadLine();
                            if (cart.Contains(removeItem))
                            {
                                cart.Remove(removeItem);
                                Console.WriteLine($" '{removeItem}' removed from cart.");
                            }
                            else
                            {
                                Console.WriteLine($" '{removeItem}' is not in the cart.");
                            }
                            break;

                        case "3": 
                            Console.WriteLine("\n Current Cart Contents:");
                            if (cart.Count == 0)
                            {
                                Console.WriteLine("Cart is empty.");
                            }
                            else
                            {
                                foreach (string item in cart)
                                {
                                    Console.WriteLine($"- {item}");
                                }
                            }
                            break;

                        case "4": 
                            cart.Clear();
                            Console.WriteLine(" Cart cleared.");
                            break;

                        case "5": 
                            Console.WriteLine(" Exiting shopping cart system. Goodbye!");
                            running = false;
                            break;

                        default:
                            Console.WriteLine(" Invalid option. Please select 1–5.");
                            break;
                    }
                }
            
        }

    }
}

