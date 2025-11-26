using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;

namespace ListTasks
{
    class Task7
    {
        public static void Run()
        {
            Console.Write("\nWrite any string: ");
            string input = "";
            input = Console.ReadLine();

            Console.Write("\nWrite any word to censor in text: ");
            string badWord = "";
            badWord = Console.ReadLine();

            string[] words = input.Split(' ');

            string newText = "";
            foreach (string word in words)
            {
                char lastChar = word[word.Length - 1];

                string mainWord;
                char punctuation;

                if (char.IsPunctuation(lastChar))
                {
                    mainWord = word.Substring(0, word.Length - 1);
                    punctuation = lastChar;
                }
                else
                {
                    mainWord = word;
                    punctuation = '\0';
                }

                if (mainWord == badWord)
                {
                    int lengthOfBadWord = badWord.Length;
                    string newWord = new string('*', lengthOfBadWord);
                    newText += newWord + punctuation + ' ';
                }
                else
                {
                    newText += word + ' ';
                }
            }

            Console.WriteLine($"Result: \n{newText}");
        }
    }
}
