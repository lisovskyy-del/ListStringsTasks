using System;
using System.Collections.Generic;
using System.Text;

namespace ListTasks
{
    class Task3
    {
        public static void Run()
        {
            Console.Write("\nWrite any string: ");
            string input = "";
            input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("Error! String cant be null!");
                return;
            }

            Console.Write("Enter shift number: ");
            int shift = int.Parse(Console.ReadLine());

            string encrypted = "";
            string decrypted = "";

            foreach (char c in input)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    encrypted += (char)((c - 'A' + shift) % 26 + 'A');
                }
                else if (c >= 'a' && c <= 'z')
                {
                    encrypted += (char)((c - 'a' + shift) % 26 + 'a');
                }
                else
                {
                    encrypted += c;
                }
            }

            foreach (char c in encrypted)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    decrypted += (char)((c - 'A' - shift + 26) % 26 + 'A');
                }
                else if (c >= 'a' && c <= 'z')
                {
                    decrypted += (char)((c - 'a' - shift + 26) % 26 + 'a');
                }
                else
                {
                    decrypted += c;
                }
            }


            Console.WriteLine($"Encrypted text: {encrypted}");
            Console.WriteLine($"Decrypted text: {decrypted}");
        }
    }
}
