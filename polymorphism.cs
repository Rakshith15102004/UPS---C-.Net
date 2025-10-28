using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace oops
{
    internal class polymorphism
    {
        public int add(int a , int b)
        {
            Console.WriteLine("Sum of two integers: " + (a + b));
            return a + b;

        }
        public double add(double a , double b)
        {
            Console.WriteLine("Sum of two doubles: " + (a + b));
            return a + b;
        }
        public string add(string a , string b )
        {
            Console.WriteLine("Sum of three integers: " + (a + b ));
            return a + b;
        }
        


    }

    class Subraction : polymorphism
    {
        public int add(int a , int b)
        {
            base.add(a , b);
            Console.WriteLine("the subracion is of two integers is " + (a - b));
            return a - b;
        }

    }




}
