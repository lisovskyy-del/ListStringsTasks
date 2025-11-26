using System;
using System.Collections.Generic;
using System.Text;

namespace ListTasks
{
    class Task2
    {
        public static void Run()
        {
            int[,] A = new int[5, 5];
            Random rnd = new Random();
            for (int row = 0; row < A.GetLength(0); row++)
            {
                for (int col = 0; col < A.GetLength(1); col++)
                {
                    A[row, col] = rnd.Next(-100, 100);
                    Console.Write($"{A[row, col],5} ");
                }
                Console.WriteLine();
            }

            int minValue = 0, maxValue = 0, minRow = 0
                , minCol = 0, maxRow = 0, maxCol = 0;

            for (int row = 0; row < A.GetLength(0); row++)
            {
                for (int col = 0; col < A.GetLength(1); col++)
                {
                    if (A[row, col] > maxValue)
                    {
                        maxValue = A[row, col];
                        maxRow = row;
                        maxCol = col;
                    }

                    if (A[row, col] < minValue)
                    {
                        minValue = A[row, col];
                        minRow = row;
                        minCol = col;
                    }
                }
            }

            Console.WriteLine($"\nMax: {maxValue} at ({maxRow},{maxCol})");
            Console.WriteLine($"Min: {minValue} at ({minRow},{minCol})");

            int maxIndex = maxRow * 5 + maxCol;
            int minIndex = minRow * 5 + minCol;

            int start = Math.Min(maxIndex, minIndex) + 1;
            int end = Math.Max(maxIndex, minIndex) - 1;

            int sumBetween = 0;

            for (int idx = start; idx <= end; idx++)
            {
                int r = idx / 5;
                int c = idx % 5;
                sumBetween += A[r, c];
            }

            Console.WriteLine($"Sum of elements between min and max (exclusive): {sumBetween}");
        }
    }
}
