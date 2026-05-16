using publicDatalibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PublicAccessMain
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student obj = new Student();
            obj.display();
            Console.WriteLine($"Id:{obj.id},Name:{obj.name},age:{obj.age}");
        }
    }
}
