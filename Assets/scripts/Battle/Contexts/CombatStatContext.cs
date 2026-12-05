using UnityEngine;

public class CombatStatContext : CombatContext
{
    public StatType stat;
    public float value;
    public Character character;

    public CombatStatContext(Combatant owner, StatType stat, float value)
    {
        attacker = owner;
        character = owner.character;
        target = owner;
        this.stat = stat;
        this.value = value;
    }

    public CombatStatContext(Character owner, StatType stat, float value)
    {
        character = owner;
        this.stat = stat;
        this.value = value;
    }
    
}