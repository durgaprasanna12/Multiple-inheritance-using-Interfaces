using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    interface Interface1
    {
        void Test();//method
        void Show(); //another method
    }
    interface Interface2
    {
        void Test();
        void Show();
    }
     class MultipleInheritanceTest: Interface1, Interface2
    {
        public void Test()
        {
            Console.WriteLine("Interfaces method implemented in child class");
        }
        void Interface1.Show()
        {
            Console.WriteLine("Decalred in interface1 and implemented in class.");
        }
        void Interface2.Show()
        {
            Console.WriteLine("Decalred in interface2 and implemented in class.");
        }

        static void Main()
        {
            MultipleInheritanceTest obj= new MultipleInheritanceTest();
            obj.Test();
            Interface1 i1 = obj; //reference of interface1
            i1.Show(); //calls the show method of interface1
            Interface1 i2 = obj; //reference of interface2
            i2.Show(); //calls the show method of interface2

            Console.ReadLine();
        }
    }
}
