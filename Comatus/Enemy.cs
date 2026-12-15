namespace Comatus;

class Enemy : IDamageable
{
    public int maxHealth {get; set;}
    public int health {get; set;}
    public int maxStamina {get; set;}
    public int stamina {get; set;}
    public String name {get; set;}

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health < 0)
        {
            health = 0;
        }
    }
}