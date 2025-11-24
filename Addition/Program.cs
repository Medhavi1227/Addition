using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Addition
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            Console.WriteLine("Addition Of two numbers " + calculator.Addition(10, 20));
            Console.WriteLine("Substraction of two number " + calculator.Substraction(10, 20));
            Console.WriteLine("Multiplication of two number" + calculator.Multiplication(10, 20));
            Console.WriteLine("Division of two number" + calculator.Division(10, 20));
            Console.WriteLine(result);
            Console.ReadLine();
           

        }
    }
}
