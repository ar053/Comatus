using System.Collections.Generic;

namespace Comatus;

class Move
{
    public String name {get; set;}
    public MoveTarget target {get; set;}
    public int staminaCost {get; set;}
    public int damage {get; set;}
    

    public Move(String name, MoveTarget target, int staminaCost, int damage)
    {
        this.name = name;
        this.staminaCost = staminaCost;
        this.damage = damage;
        this.target = target;
    }

    public void Execute(Combatant user, List<Combatant> targets)
    {
        if (user.stamina >= staminaCost)
        {
            user.stamina -= staminaCost;

            foreach(Combatant target in targets)
            {
                target.TakeDamage(damage);
            }
        }
        
    }


}

public enum MoveTarget
{
    AllEnemies,
    SingleEnemy,
    Self
}
