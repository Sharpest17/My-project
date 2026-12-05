using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "StatusEffect", menuName = "RPG/StatusEffect/BuffOrDebuff")]
public class BuffOrDebuff : StatusEffect
{

    public override void OnHook(HookType hook, CombatContext ctx)
    {
    }
}
