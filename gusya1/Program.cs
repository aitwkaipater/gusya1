using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Student s = new Student
        {
            Name = "Ivan",
            Course = 2
        };

        Console.WriteLine($"{s.Name}, курс {s.Course}");
    }
}

class Student
{
    public string Name;
    public int Course;
}
