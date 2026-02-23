using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter starting number: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Enter ending number: ");
        int end = int.Parse(Console.ReadLine());

        Console.WriteLine("Prime numbers between " + start + " and " + end + " are:");

        for (int i = start; i <= end; i++)
        {
            if (i < 2)
                continue;

            bool isPrime = true;

            for (int j = 2; j <= i / 2; j++)
            {
                if (i % j == 0)
                {
                    isPrime = false;
                    break;
                }
            }

            if (isPrime)
                Console.Write(i + " ");
        }
    }
}