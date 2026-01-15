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
            Console.WriteLine($"Приятно познакомиться");
            Console.WriteLine("Хочешь поговорить о Batman Arkham?");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "да":
                    Console.WriteLine("Серия игр Batman: Arkham — серия приключенческих компьютерных игр," +
                        " основанных на комиксах о Бэтмене. Разработкой игр занимались Rocksteady Studios и WB Games Montreal," +
                        " издательством — Eidos Interactive и Warner Bros. Interactive Entertainment");
                    break;
                case "нет":
                    Console.WriteLine("ПОТРАЧЕНО");
                    break;
            }
        }
    }
}
