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
            Player player = new Player(100, 20, "");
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
            while(player.health > 0)
            {
                Enemy enemy1 = new Enemy(20, 10, "Goblin 1");
                Enemy enemy2 = new Enemy(20, 10, "Goblin 2");
                Enemy enemy3 = new Enemy(20, 10, "Goblin 3");

                if(isTurn)
                {
                    player.Attack(enemy1);
                    player.Attack(enemy2);
                    player.Attack(enemy3);
                    isTurn = false;
                }
                else
                {
                    enemy1.Attack(player);
                    enemy2.Attack(player);
                    enemy3.Attack(player);
                    isTurn = true;
                }
            }
            


        }

        private static void clear() => Console.Clear();
    }
}