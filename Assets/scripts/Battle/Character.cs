using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu]
public class Character : ScriptableObject
{
    public string characterName;
    public bool isPlayerControlled;
    public int baseMaxHP;
    public int baseStrength;
    public int baseMagic;
    public int baseDefense;
    public int baseResistance;
    public int baseSpeed;
    public int baseSkill;
    public int baseLuck;
    public int baseMove;

    public int maxSP;

    public List<Skill> skills;
    public List<Skill> learnedSkills;

    public List<PassiveSkill> passives;
    public List<PassiveSkill> learnedPassives;

    public List<Equipment> equipment;

    public int GetModifiedStat(StatType stat)
    {
        int value;

    switch (stat)
    {
        case StatType.Strength: value = baseStrength; break;
        case StatType.Magic: value = baseMagic; break;
        case StatType.Defense: value = baseDefense; break;
        case StatType.Resistance: value = baseResistance; break;
        case StatType.Speed: value = baseSpeed; break;
        case StatType.Skill: value = baseSkill; break;
        case StatType.Luck: value = baseLuck; break;
        case StatType.Move: value = baseMove; break;
        case StatType.MaxHP: value = baseMaxHP; break;
        case StatType.MaxSP: value = maxSP; break;
        default: return 0;
    }

    //Debug.Log($"Requested combat stat: {stat}, base value is {value}");

    StatContext ctx = new StatContext(this, stat, value);
    foreach(var equipped in equipment)
        {
            equipped.ModifyStat(ctx);
        }
    foreach(var passive in passives)
        {
            passive.ModifyStat(ctx);
        }
    return Mathf.RoundToInt(ctx.GetFinal());
    }

    public float GetModifiedCombatStat(StatType stat)
    {
        float value;

    switch (stat)
    {
        case StatType.Accuracy: value = (GetModifiedStat(StatType.Skill)*1.5f)+GetModifiedStat(StatType.Luck); break;
        case StatType.Evasion: value = GetModifiedStat(StatType.Speed)+(GetModifiedStat(StatType.Skill)/2f); break;
        case StatType.CritChance: value = (GetModifiedStat(StatType.Skill)/2f)+GetModifiedStat(StatType.Luck); break;
        case StatType.CritAvoid: value = GetModifiedStat(StatType.Luck); break;
        case StatType.ActionSpeed: value = GetModifiedStat(StatType.Move)+(GetModifiedStat(StatType.Speed)/2); break;
        default: return 0;
    }
    //Debug.Log($"Requested combat stat: {stat}, base value is {value}");

    CombatStatContext ctx = new CombatStatContext(this, stat, value);
    foreach(var equipped in equipment)
        {
            equipped.ModifyCombatStat(ctx);
        }
    foreach(var passive in passives)
        {
            passive.ModifyCombatStat(ctx);
        }

    return ctx.value;
    }
}