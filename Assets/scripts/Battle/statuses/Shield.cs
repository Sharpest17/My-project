using UnityEngine;

[CreateAssetMenu(fileName = "StatusEffect", menuName = "RPG/StatusEffect/Shield")]
public class Shield : StatusEffect
{

    public StatType statType;

    public override void OnHook(HookType hook, CombatContext ctx)
    {
        if ((hook == HookType.StatusApplied|| hook == HookType.StatusRefreshed)&&ctx is StatusContext sts)
        {
            // Calculate and apply shield
        
            if(sts.status == this)
            {
            ShieldContext shd = new ShieldContext(
                owner, 
                holder,
                0,
                count,
                statType,
                duration
                );

            BattleMath.CalculateShielding(shd);

            holder.ModifyShield(shd);
        }
        }
    }
}
