using System;
using Task5;

namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Task 5: Loops ===\n");

            LoopsDemo loopDemo = new LoopsDemo();

            loopDemo.ForLoopSum();
            loopDemo.WhileLoopExample();
            loopDemo.ForeachLoopSum();

            Console.WriteLine("\nTask 5 completed successfully!");
            Console.ReadKey();
        }
    }
}
