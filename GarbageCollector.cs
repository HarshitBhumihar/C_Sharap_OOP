using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_OOP
{
    internal class GarbageCollector
    {
        public GarbageCollector()
        {
            Console.WriteLine("GarbageCollector object created.");
        }
        ~GarbageCollector() {

            Console.WriteLine("Object destroyed");
        }

    }
}
