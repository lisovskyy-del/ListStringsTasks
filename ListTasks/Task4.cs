using System;
using System.Collections.Generic;
using System.Text;

namespace ListTasks
{
    class Task4
    {
        public static void Run()
        {
            int[,] A = new int[2, 2];
            int[,] B = new int[2, 2];
            Random rnd = new Random();
            for (int row = 0; row < A.GetLength(0); row++)
            {
                for (int col = 0; col < A.GetLength(1); col++)
                {
                    A[row, col] = rnd.Next(1, 20);
                    Console.Write($"{A[row, col],5} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            for (int row = 0; row < B.GetLength(0); row++)
            {
                for (int col = 0; col < B.GetLength(1); col++)
                {
                    B[row, col] = rnd.Next(1, 20);
                    Console.Write($"{B[row, col],5} ");
                }
                Console.WriteLine();
            }

            Console.Write($"Enter a number to prod both arrays: ");
            int number = int.Parse(Console.ReadLine());

            for (int row = 0; row < A.GetLength(0); row++)
            {
                for (int col = 0; col < A.GetLength(1); col++)
                {
                    A[row, col] *= number;
                    Console.Write($"{A[row, col],5} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            for (int row = 0; row < B.GetLength(0); row++)
            {
                for (int col = 0; col < B.GetLength(1); col++)
                {
                    B[row, col] *= number;
                    Console.Write($"{B[row, col],5} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            int[,] sumResult = new int[2, 2];

            for (int row = 0; row < A.GetLength(0); row++)
            {
                for (int col = 0; col < A.GetLength(1); col++)
                {
                    sumResult[row, col] = A[row, col] + B[row, col];
                    Console.Write($"{sumResult[row, col],5} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            int[,] prodResult = new int[2, 2]; 

            for (int row = 0; row < A.GetLength(0); row++)
            {
                for (int col = 0; col < A.GetLength(1); col++)
                {
                    prodResult[row, col] = 0;

                    for (int k = 0; k < A.GetLength(1); k++)
                    {
                        prodResult[row, col] += A[row, k] * B[k, col];
                        Console.Write($"{prodResult[row, col],5} ");
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}
