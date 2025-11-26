using System;
using System.Collections.Generic;
using System.Text;

namespace ListTasks
{
    class Task1
    {
        public static void Run()
        {
            int[] A = new int[5];
            double[,] B = new double[3, 4];

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"Enter a number for element {i} between 0-100: ");
                int number = int.Parse(Console.ReadLine());
                if (number > 0 && number < 100)
                {
                    A[i] = number;
                }
                else
                {
                    Console.Write($"Error! {number} is invalid number!");
                }
            }

            Random rnd = new Random();
            for (int row = 0; row < B.GetLength(0); row++)
            {
                for (int col = 0; col < B.GetLength(1); col++)
                {
                    B[row, col] = rnd.NextDouble();
                }
            }

            Console.WriteLine("\nArray A: ");
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"{A[i]} ");
            }

            Console.WriteLine("\nArray B: ");
            for (int row = 0; row < B.GetLength(0); row++)
            {
                for (int col = 0; col < B.GetLength(1); col++)
                {
                    Console.Write(B[row, col] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nMin, Max for Array A: ");
            int maxA = A[0];
            int minA = A[0];
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] > maxA)
                {
                    maxA = A[i];
                }

                if (A[i] < minA)
                {
                    minA = A[i];
                }
            }

            Console.WriteLine($"Max: {maxA}");
            Console.WriteLine($"Min: {minA}");

            Console.WriteLine("\nMin, Max for Array B: ");
            double maxB = B[0, 0];
            double minB = B[0, 0];
            for (int row = 0; row < B.GetLength(0); row++)
            {
                for (int col = 0; col < B.GetLength(1); col++)
                {
                    if (B[row, col] > maxB)
                    {
                        maxB = B[row, col];
                    }

                    if (B[row, col] < minB)
                    {
                        minB = B[row, col];
                    }
                }
            }

            Console.WriteLine($"Max: {maxB}");
            Console.WriteLine($"Min: {minB}");

            int sumA = 0;
            for (int i = 0; i < A.Length; i++)
            {
                sumA += A[i];
            }
            Console.WriteLine($"\nSum of all elements in Array A: {sumA} ");

            double sumB = 0;
            for (int row = 0; row < B.GetLength(0); row++)
            {
                for (int col = 0; col < B.GetLength(1); col++)
                {
                    sumB += B[row, col];
                }
            }

            Console.WriteLine($"\nSum of all elements in Array B: {sumB} ");

            int prodA = 1;
            for (int i = 0; i < A.Length; i++)
            {
                prodA *= A[i];
            }
            Console.WriteLine($"\nProd of all elements in Array A: {prodA} ");

            double prodB = 1;
            for (int row = 0; row < B.GetLength(0); row++)
            {
                for (int col = 0; col < B.GetLength(1); col++)
                {
                    prodB *= B[row, col];
                }
            }

            Console.WriteLine($"\nProd of all elements in Array B: {prodB} ");

            int evenSumA = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 2 == 0)
                {
                    evenSumA += A[i];
                }
            }
            Console.WriteLine($"\nSum of all even elements in Array A: {evenSumA} ");

            double oddSumB = 0;
            for (int row = 0; row < B.GetLength(0); row++)
            {
                for (int col = 0; col < B.GetLength(1); col++)
                {
                    if (B[row, col] % 2 != 0)
                    {
                        oddSumB += B[row, col];
                    }
                }
            }
            Console.WriteLine($"\nSum of all odd elements in Array B: {oddSumB} ");
        }
    }
}
