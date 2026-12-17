namespace Comatus;

class Enemy : Combatant
{
    Enemy(int maxHealth, int maxStamina, String name)
    {
        this.maxHealth = maxHealth;
        this.health = maxHealth;
        this.maxStamina = maxStamina;
        this.stamina = maxStamina;
        this.name = name;
    }
}