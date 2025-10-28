using System.ComponentModel;

namespace oops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //class4 class4 = new class4();
            //int a =  class4.add( 10 , 2);
            //int b = class4.sub( 10 , 2);
            //class4.mul(a , b);
            //class4.div( a , b);

            //polymorphism
            polymorphism polymorphism = new polymorphism();
            polymorphism.add(10, 20);
            polymorphism.add(10.5, 20.5);
            polymorphism.add("Hello ", "World");

            Subraction subraction = new Subraction();
            subraction.add(10, 20);
            subraction.add(10.5, 12.9);
            operations_polymorphism operations_Polymorphism = new operations_polymorphism();
            operations_Polymorphism.vehicale();



        }
    }
}
