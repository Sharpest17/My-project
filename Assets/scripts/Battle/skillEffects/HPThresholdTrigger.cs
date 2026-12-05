using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "HPThresholdTrigger", menuName = "RPG/SkillEffect/HPThresholdTrigger")]
public class HPThresholdTrigger : SkillEffect
{
    public bool targetsHp;
    public bool triggerAbove;
    public SkillEffect skillEffect;
    public bool repeatable;
    public float hpThreshold = 0.25f;

    public override void Apply(Combatant user, List<Combatant> targets, Skill skill, SkillContext skillctx)
    {
        float hpPercent = (float)user.currentHP / user.GetModifiedStat(StatType.MaxHP);

        if (targetsHp && targets.Count > 0)
        {
            foreach (Combatant target in targets)
            {
                float targetHp = (float)target.currentHP / target.GetModifiedStat(StatType.MaxHP);

                if (triggerAbove)
                    hpPercent = Mathf.Max(hpPercent, targetHp);
                else
                    hpPercent = Mathf.Min(hpPercent, targetHp);
            }
        }

        int triggerCount = 0;

        if (repeatable)
        {
            triggerCount = triggerAbove
                ? Mathf.FloorToInt(hpPercent / hpThreshold)
                : Mathf.FloorToInt((1f - hpPercent) / hpThreshold);
        }
        else
        {
            bool conditionMet = triggerAbove
                ? hpPercent >= hpThreshold
                : hpPercent <= hpThreshold;

            triggerCount = conditionMet ? 1 : 0;
        }

        for (int i = 0; i < triggerCount; i++)
        {
            skillEffect.Apply(user, targets, skill, skillctx);
        }
    }
}
