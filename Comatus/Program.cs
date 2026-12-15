using System;
using System.ComponentModel.DataAnnotations;
using System.Security;
using System.Threading;

namespace Comatus
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isTurn = true;
            //Starting all
            Player player = new Player();
            Console.WriteLine("Hello World!");
            Console.Clear();
            Console.WriteLine("Name yourself: ");
            player.name = Console.ReadLine();
            Console.Clear();
            Console.WriteLine("Welcome, " + player.name + "!");
            Thread.Sleep(2000);
            //Begin fighting, initialize the fight manager
            clear();
            //wave 1

        }

        private static void clear() => Console.Clear();
    }
}