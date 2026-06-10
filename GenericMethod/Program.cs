using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericMethod
{
    class Myclass
    {
        internal void Display<T>(T u)
        {
            Console.WriteLine(u);
        }
        internal void Add<T>(T a,T b)
        { 

            Console.WriteLine("Value of a is "+a);
            Console.WriteLine("Value of b is " + b);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Myclass obj= new Myclass();
            obj.Display<int>(100);
            obj.Display<string>("Hello");
            obj.Display<double>(3.14);
            obj.Display<bool>(true);
            obj.Add<int>(10,20);
            obj.Add<string>("Hello", "World");
            obj.Add<double>(3.14, 2.17);
            obj.Add<bool>(false, true);

        }
    }
}
