using System;
using System.Collections.Generic;
using System.Text;

namespace ListTasks
{
    class Task5
    {
        public static void Run()
        {
            Console.Write("\nWrite any string: ");
            string input = "";
            input = Console.ReadLine();

            string normalizedString = "";

            foreach (char c in input)
            {
                if (c == '+' || c == '-')
                {
                    if (normalizedString.Length > 0 && normalizedString[normalizedString.Length - 1] != ' ')
                    {
                        normalizedString += ' ';
                    }

                    normalizedString += c;

                    normalizedString += ' ';
                }
                else
                {
                    normalizedString += c;
                }
            }

            Console.WriteLine($"Normalized string: {normalizedString}");

            string[] parts = normalizedString.Split(' ');


            int result = int.Parse(parts[0]);

            for (int i = 1; i < parts.Length - 1; i += 2)
            {
                string op = parts[i];
                int number = int.Parse(parts[i + 1]);

                if (op == "+")
                {
                    result = result + number;
                }
                else if (op == "-")
                {
                    result = result - number;
                }
            }

            Console.WriteLine($"Result: {result}");
        }
    }
}
