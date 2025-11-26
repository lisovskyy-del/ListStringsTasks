using System;
using System.Collections.Generic;
using System.Text;

// HOW DOES THIS WORK: STRING HAS TO BE ENTERED IN COMMAND LINE AND NOT INSIDE OF PROGRAM. TO EXECUTE CODE SUCCESFULLY, DO THIS (ON VISUAL STUDIO):
// PROJECT -> PROPERTIES -> DEBUG -> APPLICATION ARGUMENTS (OR TYPE COMMAND INSIDE OF SEARCH BAR), ENTER ""HELLO WORLD" 3". "HELLO WORLD" - IS YOUR STRING, AND 3 - IS THE SHIFT NUMBER;

namespace ListTasks
{
    class Task8
    {
        public static void Run(string[] args)
        {
            string text = args[0];
            int key = int.Parse(args[1]);

            string result = "";

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    result += (char)((c - offset + key) % 26 + offset);
                }
                else
                {
                    result += c;
                }
            }

            Console.WriteLine(result);
        }
    }
}