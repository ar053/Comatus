using System;

namespace Comatus
{
    class Character
    {
        public string Name;
        public int Health;
        public int MaxHealth;
        public int Attack;
        public int Defense;
        public int Agility;
        public int Luck;
        public int Stamina;
        public int MaxStamina;
        public string[] Inventory = new string[0];
        public string[] Skills = new string[0];

        public Character(string name, int health, int maxHealth, int attack, int defense, int agility, int luck, int stamina, int maxStamina)
        {
            this.Name = name;
            this.Health = health;
            this.MaxHealth = maxHealth;
            this.Attack = attack;
            this.Defense = defense;
            this.Agility = agility;
            this.Luck = luck;
            this.Stamina = stamina;
            this.MaxStamina = maxStamina;
        }
    }
}