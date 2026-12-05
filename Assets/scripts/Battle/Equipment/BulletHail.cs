using UnityEngine;

[CreateAssetMenu(fileName = "Equipment", menuName = "RPG/Equipment/BulletHail")]
public class BulletHail : Equipment
{
    public override void OnHook(HookType hook, CombatContext ctx)
    {
        if(ctx is CostContext cost)
        {
            if(hook == HookType.ModifySkillCost && cost.attacker == owner)
            {
                if((cost.skill.tags&SkillTag.ranged)!=0)
                {
                    cost.tpMod +=2;
                }
            }
        }
        if(ctx is SkillContext skillctx)
        {
            if(skillctx.attacker == owner&&((skillctx.skill.tags & SkillTag.ranged) != 0))
            {
                if(hook == HookType.SkillUsed)
                {
                    BattleManager.Instance.AddMessage($"{owner.character.characterName} continues their attack");
                    BattleManager.Instance.TriggerSkill(owner, skillctx.skill, skillctx.targets);
                }
            }
        }
    }
}
