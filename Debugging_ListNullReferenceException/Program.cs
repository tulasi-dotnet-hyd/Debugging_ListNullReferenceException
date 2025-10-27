using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Debugging_ListNullReferenceException
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> students = null;
           // List<string> students = new List<string>();

            students.Add("John");

            Console.WriteLine("Student added successfully!");
        }
    }
}
