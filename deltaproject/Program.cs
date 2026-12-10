using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace deltaproject
{
    internal class Program : Account
    {
        static void Main(string[] args)
        {
            /* for (int i = 0; i < 7176; i++)
             {
                 Console.Write("#");
             }*/


            string heslo_spravne = "123";
            string heslo;
            string komand = "";
            string jmeno;




            Console.WriteLine("Loading...");
            Thread.Sleep(1000);
            Console.WriteLine(".");
            Thread.Sleep(1000);
            Console.WriteLine("Loading ok");
            Thread.Sleep(500);
            Console.Clear();


            do
            {
                Console.Clear();

                Console.WriteLine("File   Edit   View   Favorites   Help");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Address: https://www.wasteallmoney.cz");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Vitame vas u WasteAllMoney");
                Console.WriteLine();
                Console.WriteLine("Zarigistrujte se prosim");
                Console.Write("Napiste svoje jmeno: ");
                jmeno = Console.ReadLine();
                Console.Write("Napiste svoje heslo: ");
                heslo = Console.ReadLine();

            } while (heslo != heslo_spravne);

            while (true)
            {
                Console.Clear();

                Console.WriteLine("File   Edit   View   Favorites   Help");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Address: https://www.wasteallmoney.cz");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine($"Vitame {jmeno} u WasteAllMoney");
                Console.WriteLine();
                Console.WriteLine("My jsme luxusni internet kasino kde muzete ziskat hodne penez");
                Console.WriteLine("WARNING! Tohle neni scam zkuste to");
                Console.WriteLine();
                Console.WriteLine("Pro pohyb v projektu používejte příkazový řádek");
                Console.WriteLine("Stranky:");
                Console.WriteLine("/home");
                Console.WriteLine("/games");
                Console.WriteLine("/balance");
                Console.WriteLine("/exit");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("--------------------------------------");
                Console.Write(">");
                komand = Console.ReadLine();

                switch (komand)
                {
                    case "/balance":
                        Console.WriteLine("Balance: " + Account.balance);
                        Console.ReadKey();
                        break;

                    case "/home":
                        games();
                        break;

                    case "/games":
                        games();
                        break;

                    case "/exit":
                        return;

                    default:
                        Console.WriteLine("Unknown command!");
                        Console.ReadKey();
                        continue;
                }


                static void games()
                {
                    Console.Clear();
                    string komand = "";
                    Console.WriteLine("File   Edit   View   Favorites   Help");
                    Console.WriteLine("--------------------------------------");
                    Console.WriteLine("Address: https://www.wasteallmoney.cz");
                    Console.WriteLine("--------------------------------------");
                    Console.WriteLine("Hry:");
                    Console.WriteLine("/home");
                    Console.WriteLine("/blackjack");
                    Console.WriteLine("/ruleta");
                    Console.WriteLine("/vyherni_automat");
                    Console.WriteLine("/exit");
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine("--------------------------------------");
                    Console.Write(">");
                    komand = Console.ReadLine();

                    switch (komand)
                    {
                        case "/home":
                            return;

                        case "/blackjack":

                            break;

                        case "/ruleta":
                            ruleta();
                            break;

                        case "/vyherni_automat":
                            automat();
                            break;

                        case "/exit":
                            Environment.Exit(0);
                            break;

                        default:
                            Console.WriteLine("Unknown command!");
                            Console.ReadKey();
                            break;
                    }
                }

                static void ruleta()
                {
                    Random random = new Random();

                    while (true)
                    {
                        Console.Clear();

                        Console.WriteLine("File   Edit   View   Favorites   Help");
                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Address: https://www.wasteallmoney.cz");
                        Console.WriteLine("--------------------------------------");

                        Console.WriteLine("Balance: " + balance);
                        Console.WriteLine();
                        Console.WriteLine("1. Red");
                        Console.WriteLine("2. Black");
                        Console.WriteLine("3. Green");
                        Console.WriteLine("0. Exit");

                        Console.Write("\nChoose: ");

                        string choice = Console.ReadLine();

                        if (choice == "0")
                            return;

                        if (choice != "1" && choice != "2" && choice != "3")
                        {
                            Console.WriteLine("Invalid command!");
                            Console.ReadKey();
                            continue;
                        }

                        Console.Write("\nBet: ");

                        if (!int.TryParse(Console.ReadLine(), out int bet) ||
                            bet <= 0 || bet > Account.balance)
                        {
                            Console.WriteLine("Invalid bet!");
                            Console.ReadKey();
                            continue;
                        }

                        Account.balance -= bet;

                        Console.WriteLine("\nSpinning...");
                        Thread.Sleep(1500);

                        int number = random.Next(0, 37);

                        string color;

                        if (number == 0)
                            color = "GREEN";
                        else if (new int[] {
                            1, 3, 5, 7, 9, 12, 14, 16, 18,
                            19, 21, 23, 25, 27, 30, 32, 34, 36
                        }.Contains(number))
                            color = "RED";
                        else
                            color = "BLACK";

                        Console.WriteLine("\n================================");
                        Console.WriteLine("Number: " + number);
                        Console.WriteLine("Color: " + color);
                        Console.WriteLine("================================");

                        bool win = false;
                        int multiplier = 0;

                        if (choice == "1" && color == "RED")
                        {
                            win = true;
                            multiplier = 2;
                        }
                        else if (choice == "2" && color == "BLACK")
                        {
                            win = true;
                            multiplier = 2;
                        }
                        else if (choice == "3" && color == "GREEN")
                        {
                            win = true;
                            multiplier = 36;
                        }

                        if (win)
                        {
                            int winnings = bet * multiplier;
                            Account.balance += winnings;

                            Console.WriteLine("\nYOU WON!");
                            Console.WriteLine("Winnings: " + winnings);
                        }
                        else
                        {
                            Console.WriteLine("\nYOU LOST!");
                        }

                        Console.WriteLine("Balance: " + balance);

                        Console.WriteLine("\nPress ENTER...");
                        Console.ReadLine();

                        if (balance == 0)
                        {
                            Console.WriteLine("No chips left!");
                            Console.ReadKey();
                            return;
                        }
                    }
                }


                static void automat()
                {
                    Random random = new Random();

                    string[] symbols =
                    {
                        "CHERRY",
                        "LEMON",
                        "BELL",
                        "DIAMOND",
                        "SEVEN"
                    };

                    while (true)
                    {
                        Console.Clear();

                        Console.WriteLine("File   Edit   View   Favorites   Help");
                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Address: https://www.wasteallmoney.cz");
                        Console.WriteLine("--------------------------------------"); ;

                        Console.WriteLine("Balance: " + Account.balance);

                        Console.WriteLine("\n1. Spin");
                        Console.WriteLine("0. Exit");

                        Console.Write("\nChoose: ");

                        string choice = Console.ReadLine();

                        if (choice == "0")
                            return;

                        if (choice != "1")
                        {
                            Console.WriteLine("Invalid command!");
                            Console.ReadKey();
                            continue;
                        }

                        Console.Write("\nBet: ");

                        if (!int.TryParse(Console.ReadLine(), out int bet) ||
                            bet <= 0 || bet > Account.balance)
                        {
                            Console.WriteLine("Invalid bet!");
                            Console.ReadKey();
                            continue;
                        }

                        Account.balance -= bet;

                        Console.WriteLine("\nSpinning...");
                        Thread.Sleep(1000);

                        string slot1 = symbols[random.Next(symbols.Length)];
                        string slot2 = symbols[random.Next(symbols.Length)];
                        string slot3 = symbols[random.Next(symbols.Length)];

                        Console.WriteLine("\n============================");
                        Console.WriteLine($"| {slot1,-8} |");
                        Console.WriteLine($"| {slot2,-8} |");
                        Console.WriteLine($"| {slot3,-8} |");
                        Console.WriteLine("============================");

                        int multiplier = 0;

                        if (slot1 == slot2 && slot2 == slot3)
                        {
                            switch (slot1)
                            {
                                case "SEVEN":
                                    multiplier = 10;
                                    break;

                                case "DIAMOND":
                                    multiplier = 7;
                                    break;

                                case "BELL":
                                    multiplier = 5;
                                    break;

                                case "CHERRY":
                                    multiplier = 4;
                                    break;

                                case "LEMON":
                                    multiplier = 3;
                                    break;
                            }
                        }
                        else if (slot1 == slot2 || slot2 == slot3 || slot1 == slot3)
                        {
                            multiplier = 2;
                        }

                        if (multiplier > 0)
                        {
                            int winnings = bet * multiplier;

                            Account.balance += winnings;

                            Console.WriteLine("\nYOU WON!");
                            Console.WriteLine("Multiplier: x" + multiplier);
                            Console.WriteLine("Winnings: " + winnings);
                        }
                        else
                        {
                            Console.WriteLine("\nYOU LOST!");
                        }

                        Console.WriteLine("\nBalance: " + Account.balance);

                        Console.WriteLine("\nPress ENTER...");
                        Console.ReadLine();
                    }
                }
                









            }
        }
    }
}
