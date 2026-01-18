using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Привет, кто ты?");
            string name = Console.ReadLine();
            Console.WriteLine($"Приятно познакомиться, {name}");
            Console.WriteLine(name.ToUpper());
        }
    }
}
