public enum HookType
{
    ModifyStat,
    ModifyCombatStat,

    ModifyDamage,
    ModifyHeal,
    ModifyShield,

    BeforeDamage,
    AfterDamage,

    BeforeHeal,
    AfterHeal,

    OnCrit,
    OnMiss,
    OnHit,
    OnKill,

    TurnStart,
    TurnEnd,
    
    UseSkill,
    SkillUsed,
    TriggerSkill,
    SkillTriggered,

    StatusModify,
    StatusApplied,
    StatusRefreshed,

    ShieldApplied,
    ShieldEnd,

    ModifySkillCost,

    ModifyTargets,

    ModifyResourceGain,

    BattleStart,
    BattleEnd,

    UnitEnters,
    UnitRemoved
}
