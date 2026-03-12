using System;

class Program
{
    static void Main(string[] args)
    {
        int count = 8;
        int first = 0;
        int second = 1;

        Console.WriteLine("Fibonacci series up to 8 elements:");
        Console.Write(first + " " + second + " ");

        for (int i = 3; i <= count; i++)
        {
            int next = first + second;
            Console.Write(next + " ");

            first = second;
            second = next;
        }
    }
}