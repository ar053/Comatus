namespace Comatus;

abstract class Combatant : IDamageable
{
    public int maxHealth {get; set;}
    public int health {get; set;}
    public int maxStamina {get; set;}
    public int stamina {get; set;}
    public String name {get; set;}
    public List<Move> moves {get; set;}

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health < 0)
        {
            health = 0;
        }
    }

    public void UseMove(Move move, List<Combatant> targets)
    {
        move.Execute(this, targets);
    }
}