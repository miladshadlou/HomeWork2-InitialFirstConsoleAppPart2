using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task4
{
    public class ArrayAnalyzer
    {
        public void AnalyzArray(int[] numbers, ref int max, out double average)
        {
            
            if (numbers.Length == 0)
            {
                max = 0;
                average = 0.0;
            }
            else
            {
                max = numbers[0];
                int sum = numbers[0];
                for (int i = 1; i < numbers.Length; i++)
                {
                    if (numbers[i] > max)
                    {
                        max = numbers[i];
                    }
                    sum += numbers[i];
                  
                }
                average = (double)sum / numbers.Length;
            }

        }
    }
}
