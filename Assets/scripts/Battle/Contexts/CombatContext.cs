using UnityEngine;
using System.Collections.Generic;

public class CombatContext
{
    public Combatant attacker;
    public Combatant target;

    public List<Combatant> targets;

        public bool cancelled;
}
