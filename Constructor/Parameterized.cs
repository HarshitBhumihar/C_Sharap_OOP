using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_OOP.Constructor
{
    internal class Parameterized
    {
        int id;
        String name;
        public Parameterized(int id,string name)
        {
            this.id = id;
            this.name = name;
        }
        public void display()
        {
            Console.WriteLine(id + " "+ name);
        }
    }
}
