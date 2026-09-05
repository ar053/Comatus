using System;

namespace Comatus
{
    class Character
    {
        public string Name { get; set; } = string.Empty;
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Agility { get; set; }
        public int Luck { get; set; }
        public int Stamina { get; set; }
        public int MaxStamina { get; set; }
        public string[] Inventory { get; set; } = new string[0];
        public string[] Skills { get; set; } = new string[0];

        public Character()
        {
            Health = MaxHealth;
            Stamina = MaxStamina;
        }
    }
}