using UnityEngine;

[CreateAssetMenu(fileName = "Passive", menuName = "RPG/PassiveEffect/CustomForge")]
public class CustomForged : PassiveSkill
{
    public SkillTag lastSkillTagsTriggered;

    public override void OnHook(HookType hook, CombatContext ctx)
    {
        if(ctx is SkillContext skillctx)
        {
            if(hook == HookType.SkillUsed&&skillctx.attacker==owner)
            {
                lastSkillTagsTriggered = skillctx.skill.tags;
                Debug.Log("last weapon triggered by owner"+lastSkillTagsTriggered);
            }
        }
        
        if(ctx is StatContext stats)
        {
            bool enhance = false;
            foreach (Equipment item in owner.equipment)
            {
                if((item.tags & lastSkillTagsTriggered) != 0)
                {
                    enhance = true;
                    break;
                }
            }
            int mult = 1;
            if(enhance)
            {
                mult = 2;
            }
            if(stats.stat == StatType.Defense&&(lastSkillTagsTriggered &SkillTag.bludgeon)!=0)
            {
                stats.finalBonus += 3*mult;
            }
            if(stats.stat == StatType.Resistance&&(lastSkillTagsTriggered & SkillTag.ranged)!=0)
            {
                stats.finalBonus+= 3*mult;
            }
            if(stats.stat == StatType.Speed&&(lastSkillTagsTriggered &SkillTag.slash)!=0)
            {
                stats.finalBonus+=5*mult;
            }
        }
    }
}
