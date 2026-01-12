using System;
using System.Diagnostics.Metrics;
using System.Diagnostics;
using CalculatorAPP.cs;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var calc = new Calculator();

            Console.WriteLine("=== Simple Calculator ===");
            Console.Write("Enter first number: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine($"{a}+ { b} = { calc.Add(a, b)}");
            Console.WriteLine($"{a} - {b} = {calc.Subtract(a, b)}");

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}