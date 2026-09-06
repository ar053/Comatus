using System;

namespace Comatus
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            Character Sam = new Character("Sam", 300, 300, 30, 8, 17, 18, 60, 80);

            Character Comatus = new Character("Swordsmaster Comatus", 3000, 3000, 10, 5, 8, 3, 50, 50);

            string[] mainChoices =
            {
                "Attack",
                "Skill",
                "Item",
                "Guard"
            };

            int cursor = 0;
            
            //Game Loop
            while (true)
            {
                Console.Clear();

                for (int i = 0; i < mainChoices.Length; i++)
                {
                    if (i == cursor)
                    {
                        Console.WriteLine("> " + mainChoices[i]);
                    }
                    else
                    {
                        Console.WriteLine(mainChoices[i]);
                    }
                }

                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.UpArrow)
                {
                    cursor--;
                    if (cursor < 0)
                    {
                        cursor = mainChoices.Length - 1;
                    }
                }
                else if (key.Key == ConsoleKey.DownArrow)
                {
                    cursor++;
                    if (cursor >= mainChoices.Length)
                    {
                        cursor = 0;
                    }
                }
                else if (key.Key == ConsoleKey.Enter || key.Key == ConsoleKey.Z)
                {
                    Console.Clear();
                    Console.WriteLine("You selected: " + mainChoices[cursor]);
                    Console.ReadKey(true);
                }
            }

        }
    }
}