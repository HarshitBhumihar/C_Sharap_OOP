using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for(int i = 0; i < 10000; i++)
            {
                GarbageCollector emp = new GarbageCollector();
            }
            Console.WriteLine("Objects created. Press any key to continue...");
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.WriteLine("Garbage collection completed. Press any key to exit...");
        }
    }
}
