using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_OOP.Polymorphishm
{
     class Program
    {
        static void Main(String[] args)
        {
            //CompileTime c = new CompileTime();
            //c.add(5, 6, 7);
            RunTime.Animal r = new RunTime.Animal2();
            r.sound();

        }

    }
}
