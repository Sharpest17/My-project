using UnityEngine;

[CreateAssetMenu(fileName = "Equipment", menuName = "RPG/Equipment/ForgeHammer")]
public class ForgeHammer : Equipment
{
    public bool lastSkillBludgeon = false;
    
    public override void OnHook(HookType hook, CombatContext ctx)
    {
        if(ctx is DamageContext dmg)
        {
            if(dmg.attacker == owner&&((dmg.skill.tags & SkillTag.bludgeon) != 0))
            {
                dmg.hitMod+=15;
            }
            if(dmg.target == owner&&lastSkillBludgeon==true)
            {
                Debug.Log($"{owner.character.characterName} raised their guard");
                dmg.critAvoMod+=15;
            }
        }
        if(ctx is SkillContext skillctx)
        {
            if(hook == HookType.UseSkill)
            {
                if(skillctx.attacker == owner)
                {
                    if((skillctx.skill.tags &SkillTag.bludgeon) !=0)
                    {
                        lastSkillBludgeon = true;
                    }
                    else
                    {
                        lastSkillBludgeon = false;
                    }
                }
            }
        }
    }
}
