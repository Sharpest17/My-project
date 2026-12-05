using UnityEngine;

[CreateAssetMenu(fileName = "Equipment", menuName = "RPG/Equipment/ChargeBlade")]
public class ChargeBlade : Equipment
{
    public int Count = 0;
    public int threshold = 0;
    public override void OnHook(HookType hook, CombatContext ctx)
    {
        if(ctx is DamageContext dmg)
        {
            if(dmg.attacker == owner&&((dmg.skill.tags & SkillTag.slash) != 0))
            {
                if(hook == HookType.ModifyDamage)
                {
                    dmg.skillPower += 2;
                }
                if(hook == HookType.OnHit)
                {
                    Count++;
                    if(Count>=threshold)
                    {
                        owner.GainResources(owner, 0, 1, true, false);
                        Count = 0;
                    }
                }
            }
        }
    }
}
