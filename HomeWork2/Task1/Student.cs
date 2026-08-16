using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task1
{
    public class Student
    {
        private string _name;
        private int _age;
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public int Age
        {
            get => _age;
            set { _age = value; }
        }

        public void Introduce()
        {
            Console.WriteLine($"Hello, my name is {_name} and i am {_age} years old.");
        }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

}
