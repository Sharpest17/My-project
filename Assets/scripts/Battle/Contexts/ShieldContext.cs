using UnityEngine;

public class ShieldContext : CombatContext
{
    public StatType scaling;
    public int Duration;
    public int finalShield;

    public int baseShield;

    public float power;
    public float powerMod = 0f;

    public float outShield = 0f;
    public float inShield = 0f;

    public ShieldContext(Combatant shielder, Combatant target, int SetShield, float power, StatType statType, int duration = 1)
    {
        this.attacker = shielder;
        this.target = target;
        this.scaling = statType;
        this.power = power;
        this.finalShield = SetShield; //fixed or calculated value
        this.Duration = duration;
    }
}
