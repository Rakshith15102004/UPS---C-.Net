using System;
using System.Collections.Generic;
using System.Text;

namespace oops
{
    internal class opps_operations
    {
        
    }
    internal class class1
    {
        public static int add(int a , int b)
        {
            Console.WriteLine("Addition method called  from class 1: " + (a + b));
            return a + b;
        }
    }
    internal class class2 : class1
    {
        public static int sub(int a , int b)
        {

            Console.WriteLine("Subtraction method called from class 2: " + (a - b) );
            return a - b;
        }
    }

    internal class class3 : class2
    {
        public static void mul(int a , int b)
        {
            
            Console.WriteLine("Multiplication method called from class 3 : " + (a * b));
        }
    }

    internal class class4 : class3
    {
        public static void div(int a , int b)
        {
            Console.WriteLine("Division method called fram class 4 : " + (a / b));
        }
    }
}
