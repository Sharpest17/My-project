using UnityEngine;
using System.Collections.Generic;

public abstract class CombatModifier : ScriptableObject
{
    public string ModifierName;
    public HookType [] hooks;

    public Combatant owner;

    public SkillTag tags;

    public string description;

    public List<StatModifier> statModifiers = new List<StatModifier>();
    public List<CombatStatModifier> combatStatModifiers = new List<CombatStatModifier>();

    public virtual void OnHook(HookType hook, CombatContext ctx) {}

    public void ModifyStat(StatContext ctx)
    {
        foreach(var mod in statModifiers)
        {
            if(mod.stat == ctx.stat)
            {
                ctx.multiplier += mod.multiplier;
                ctx.baseBonus += mod.baseBonus;
                ctx.finalBonus += mod.finalBonus;
            }
        }
    }
    public void ModifyCombatStat(CombatStatContext ctx)
    {
        foreach(var mod in combatStatModifiers)
            {
                if(mod.combatStat == ctx.stat)
                {
                    ctx.value += mod.value;
                }
            }
    }
}
