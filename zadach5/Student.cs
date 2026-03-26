using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadach5
{
    public class Student
    {
        public string name;
        public int age;

        // Constructor without parameters
        public Student() : this("Иван", 18)
        {
        }

        // Constructor with one parameter
        public Student(string name) : this(name, 18)
        {
        }

        // Constructor with two parameters
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {name}, Возраст: {age}");
        }
    }
}
