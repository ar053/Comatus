using System;

namespace Comatus;

class Player : Combatant
{
    Player(int maxHealth, int maxStamina, String name)
    {
        this.maxHealth = maxHealth;
        this.health = maxHealth;
        this.maxStamina = maxStamina;
        this.stamina = maxStamina;
        this.name = name;
    }
}