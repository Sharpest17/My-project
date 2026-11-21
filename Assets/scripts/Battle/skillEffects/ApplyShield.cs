using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ApplyShield", menuName = "RPG/SkillEffect/ApplyShield")]
public class ApplyShield : SkillEffect
{
    public bool affectTargets;
    public bool ImproveValue;
    public bool ImproveDuration;
    public bool altScaling;
    public StatType altScale;
    public float PowerMod;
    public int duration;
    public int SetShield = 0;

    public override void Apply(Combatant user, List<Combatant> targets, Skill skill, SkillContext skillctx)
    {
        if(!affectTargets)
        {
            targets = new List<Combatant>{user};
        }

            foreach(var combatant in targets)
            {
                ShieldContext shield = new ShieldContext
        (
        user, 
        combatant,
        0,
        skill.power+PowerMod,
        skill.attackingStat,
        duration
        );
        
        if(altScaling)
        {
            shield.scaling = altScale;
        }


                BattleMath.CalculateShielding(shield);
                if(SetShield>0)
                {
                    shield.finalShield = SetShield;
                }
                if(ImproveValue)
                {
                    shield.finalShield+= shield.target.currentShield;
                }
                if(ImproveDuration)
                {
                    shield.Duration+= shield.target.shieldDuration;
                }
                shield.target.ModifyShield(shield);

            }
    }
}
