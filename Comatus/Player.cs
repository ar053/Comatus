using System;

namespace Comatus;

class Player : IDamageable
{
    public int maxHealth = 100;
    public int health {get; set;} = 100;
    public int maxStamina = 30;
    public int stamina {get; set;} = 30;
    public String name {get; set;} = "Player";

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health < 0)
        {
            health = 0;
        }
    }
    
}