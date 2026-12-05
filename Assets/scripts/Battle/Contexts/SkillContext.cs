using UnityEngine;
using System.Collections.Generic;

public class SkillContext : CombatContext
{
    public Skill skill;

    public float powerMod = 0f;

    public float hitMod = 0f;
    public float critMod = 0f;

    public bool lastHit;
    public bool lastCrit;
    public bool lastKOd;

    public int hitCount;
    public int critCount;
    public int koCount;

    public bool lastHealCrit;

    public int lastAttackDamage = 0;

    public int lastHealAmount = 0;

    public int actionValueMod = 0;

    public SkillContext(
        Combatant attacker,
        Skill skill,
        List<Combatant> targets)
    {
        this.attacker = attacker;
        this.skill = skill;
        this.targets = targets;
    }
}