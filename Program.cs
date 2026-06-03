using System;
using System.Text;
using Models;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Space mission 2026");

            Console.WriteLine("Select pathfinder:");
            Console.WriteLine("1. BFS (no debris cost)");
            Console.WriteLine("2. Dijkstra (debris costs 2 steps)");

            string choice1 = Console.ReadLine();
            if (choice1 != "1" && choice1 != "2")
            {
                Console.WriteLine("Invalid choice! Please enter 1 or 2.");
                return;
            }

            Console.WriteLine("How would you like your cosmic map to be created?");
            Console.WriteLine("1. Auto-generated");
            Console.WriteLine("2. Manuually generated");
            CosmicGrid grid = null;
            string choice2 = Console.ReadLine();

            if (choice2 != "1" && choice2 != "2")
            {
                Console.WriteLine("Invalid choice! Please enter 1 or 2.");
                return;
            }
            Console.Write("Enter number of rows:");
            bool isMValid = int.TryParse(Console.ReadLine(), out int m);
            if (m < 2 || m > 100 || !isMValid)
            {
                Console.WriteLine("Rows must be a number between 2 and 100!");
                return;
            }

            Console.Write("Enter number of columns:");
            bool isNValid = int.TryParse(Console.ReadLine(), out int n);
            if (n > 100 || n < 2 || !isNValid)
            {
                Console.WriteLine("Columns must be a number between 2 and 100!");
                return;
            }

            switch (choice2)
            {
                case "1":
                    Console.Write("Enter number of asteroids:");
                    bool isXValid = int.TryParse(Console.ReadLine(), out int x);
                    if (!isXValid)
                    {
                        Console.WriteLine("Rows must be at least 2 and less than 100!");
                        return;
                    }
                    MapGenerator generator = new MapGenerator(m, n, x);
                    grid = generator.Generate();
                    break;
                case "2":
                    grid = new CosmicGrid(m, n);
                    Console.WriteLine("Enter cosmic map:");
                    if (!grid.ReadMap()) return;
                    break;
            }

            if (grid == null)
            {
                Console.WriteLine("Error ocurred during grid creation!");
                return;
            }


            if (!grid.ValidateMap()) return;

            IPathFinder pathFinder = choice1 == "2"
             ? new DijkstraPathFinder(grid)
             : new BfsPathFinder(grid);

            MissionController mission = new MissionController(grid, pathFinder);
            string report = mission.Run();

            Console.WriteLine("Do you want to email the report? (y/n)");
            string choice3 = Console.ReadLine();
            if (choice3 != "y" && choice3 != "n")
            {
                Console.WriteLine("Invalid choice! Please enter y or n.");
                return;
            }
            if (choice3 == "y")
            {
                Console.Write("Enter your email:");
                string email = Console.ReadLine();
                Console.Write("Password:");
                string password = Console.ReadLine();
                Console.Write("To:");
                string reciever = Console.ReadLine();

                EmailService emailService = new EmailService(email, password, reciever);
                emailService.SendReport(report);
            }

        }
    }
}