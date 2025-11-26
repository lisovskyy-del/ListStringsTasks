using System;
using System.Collections.Generic;
using System.Text;

namespace ListTasks
{
    class Task6
    {
        public static void Run()
        {
            Console.Write("\nWrite any string: ");
            string input = "";
            input = Console.ReadLine();

            bool startOfSentence = true;

            string newText = "";

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (startOfSentence == true && char.IsLetter(c))
                {
                    newText += char.ToUpper(c);
                    startOfSentence = false;
                }
                else if (c == '.' || c == '!' || c == '?')
                {
                    newText += c;
                    startOfSentence = true;
                }
                else
                {
                    newText += c;
                }
            }

            Console.WriteLine($"Result: \n{newText}");
        }
    }
}
