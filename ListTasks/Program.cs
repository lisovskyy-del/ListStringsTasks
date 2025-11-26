using System.Threading.Tasks;

namespace ListTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose Task: ");
            Console.WriteLine("1. Task 1");
            Console.WriteLine("2. Task 2");
            Console.WriteLine("3. Task 3");
            Console.WriteLine("4. Task 4");
            Console.WriteLine("5. Task 5");
            Console.WriteLine("6. Task 6");
            Console.WriteLine("7. Task 7");
            Console.WriteLine("8. Task 8"); // READ COMMENTS IN Task8.cs
            Console.WriteLine("9. Task 9"); // READ COMMENTS IN Task9.cs
            Console.Write("Your choice: ");
            int userChoice = int.Parse(Console.ReadLine());

            if (userChoice == 1)
            {
                Task1.Run();
            }
            else if (userChoice == 2)
            {
                Task2.Run();
            }
            else if (userChoice == 3)
            {
                Task3.Run();
            }
            else if (userChoice == 4)
            {
                Task4.Run();
            }
            else if (userChoice == 5)
            {
                Task5.Run();
            }
            else if (userChoice == 6)
            {
                Task6.Run();
            }
            else if (userChoice == 7)
            {
                Task7.Run();
            }
            else if (userChoice == 8)
            {
                Task8.Run(args);
            }
            else if (userChoice == 9)
            {
                Task9.Run(args);
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }
        }
    }
}
