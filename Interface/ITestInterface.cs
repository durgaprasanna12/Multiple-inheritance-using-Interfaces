using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    interface ITestInterface1
    {
        
        void Add(int a, int b);
        
    }
    interface ITestInterface2:ITestInterface1
    {
        void Subtract(int a, int b);
    }
    class ImplementationClass:ITestInterface2
    {
        public void Add(int a, int b)
        {
            Console.WriteLine("Addition: " + (a + b));
        }
        public void Subtract(int a, int b)
        {
            Console.WriteLine("Subtraction: " + (a - b));
        }
        static void Main(string[] args)
        {
            ImplementationClass obj = new ImplementationClass();
           
            ITestInterface2 i = obj; //reference of interface
            i.Add(10, 5);
            i.Subtract(10, 5);
        }
    }
}
