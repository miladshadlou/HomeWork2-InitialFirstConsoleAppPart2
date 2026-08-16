using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task3
{
    public class Statistics
    {
        public void AnalayzeNumbers(double num1, ref double num2, out double num3)
        {
            num3 = num1 + num2;

            num2 *= num2;

            Console.WriteLine($"your first number is: {num1}");

        }
    }
}
