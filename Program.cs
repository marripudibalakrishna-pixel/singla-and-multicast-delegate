using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public delegate void delegateadd(int a, int b);

namespace singla_and_multicast_delegate
{
    public class addition
    {
        public void add(int a, int b)//we must declare body because this is not an abstract method
        
        {
            int c = a + b;
            Console.WriteLine("sum is" + c);
        }

        public void substraction(int a, int b)//we must declare body because this is not an abstract method

        {
            int c = a - b;
            Console.WriteLine("sum is" + c);
        }

        public void multiplication(int a, int b)//we must declare body because this is not an abstract method

        {
            int c = a * b;
            Console.WriteLine("sum is" + c);
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            addition a1 = new addition();
            delegateadd d1 = a1.add;
           // delegateadd d1 = a1.add;// we should not redeclare d1 because it is already declared

            d1 += a1.substraction;
             d1 += a1.multiplication;// here now we have three methods in the invocation list of delegate d1
            d1(10, 20);// here we are invoking the delegate and it will call all the three methods in the invocation list of delegate d1
             d1 -= a1.substraction;// here we are removing substraction method from the invocation list of delegate d1; remaining two methods will get inole
            d1(100, 50);
        }
    }
}
