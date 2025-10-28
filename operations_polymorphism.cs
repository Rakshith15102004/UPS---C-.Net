using System;
using System.Collections.Generic;
using System.Text;

namespace oops
{
    internal class operations_polymorphism
    {
        public virtual void  vehicale()
        {
            Console.WriteLine("This is a vehicle");
        }

    }
    class car : operations_polymorphism
    {
        public override void vehicale()
        {
            Console.WriteLine("This is a car");
        }
    }
    class bike : operations_polymorphism
    {
        public override void vehicale()
        {
            Console.WriteLine("This is a bike");
        }
    }
}
