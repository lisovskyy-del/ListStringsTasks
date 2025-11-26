using System;
using System.Collections.Generic;
using System.Text;

// READ Task8.cs FOR EXPLANATION
// PROJECT -> PROPERTIES -> DEBUG -> APPLICATION ARGUMENTS (OR TYPE COMMAND INSIDE OF SEARCH BAR), ENTER "3 3 2". 3 3 - ARE THE ROWS AND COLS, AND 2 - IS THE PRODUCTION;

namespace ListTasks
{
    class Task9
    {
        public static void Run(string[] args)
        {
            int row = int.Parse(args[0]);
            int col = int.Parse(args[1]);
            int prod = int.Parse(args[2]);

            int[,] A = new int[row, col];
            Random rnd = new Random();

            for (int rowA = 0; rowA < A.GetLength(0); rowA++)
            {
                for (int colA = 0; colA < A.GetLength(1); colA++)
                {
                    A[rowA, colA] = rnd.Next(1, 100);
                    Console.Write($"{A[rowA, colA],5} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();
            for (int rowA = 0; rowA < A.GetLength(0); rowA++)
            {
                for (int colA = 0; colA < A.GetLength(1); colA++)
                {
                    A[rowA, colA] *= prod;
                    Console.Write($"{A[rowA, colA],5} ");
                }
                Console.WriteLine();
            }
        }
    }
}