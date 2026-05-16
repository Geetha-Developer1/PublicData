using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace publicDatalibrary
{
    public class Student
    {
        public int id = 101;
        public string name = "Rama";
        public int age = 21;
        public void display()
        {
            Console.WriteLine("Student Id:" + id);
            Console.WriteLine("Student Name:" + name);
            Console.WriteLine("Student age:" + age);
        }

    }
}
