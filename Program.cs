using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Encapsulation e = new Encapsulation();
            e.setdata(22, "satyarth");
            Console.WriteLine("name is " + e.getname());
            Console.WriteLine("age is " + e.getage());
        }
    }
}
