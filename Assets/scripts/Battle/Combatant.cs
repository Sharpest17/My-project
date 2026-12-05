using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Combatant
{
    public Character character;
    public bool isPlayerControlled;
    public EnemyAI ai;

    public Team team;

    public AIProfile profile;

    // Battle-state values
    public int currentHP;

    public int currentSP;

    public int currentShield = 0;
    public int shieldDuration = 0;
    public int initiative;
    public bool hasActed;

    public bool removeOnDefeat;

    public float actionValue;
    [SerializeField] private int baseStrength;
    [SerializeField] private int baseMagic;
    [SerializeField] private int baseDefense;
    [SerializeField] private int baseResistance;
    [SerializeField] private int baseSpeed;
    [SerializeField] private int baseSkill;
    [SerializeField] private int baseLuck;
    [SerializeField] private int baseMove;
    [SerializeField] private int baseMaxHP;
    [SerializeField] private int baseMaxSP;

    public List<Equipment> equipment;
    public List<Skill> skills => character.skills;
    public List<StatusEffect> statusEffects;

    public Dictionary<DamageType, float> resistances;

    public List<PassiveSkill> passives;

    public Combatant(Character character)
    {
        this.character = character;
        statusEffects = new List<StatusEffect>();
        baseStrength = character.baseStrength;
        baseMagic = character.baseMagic;
        baseDefense = character.baseDefense;
        baseResistance = character.baseResistance;
        baseSpeed = character.baseSpeed;
        baseSkill = character.baseSkill;
        baseLuck = character.baseLuck;
        baseMove = character.baseMove;
        baseMaxHP = character.baseMaxHP;
        baseMaxSP = character.maxSP;
        isPlayerControlled = character.isPlayerControlled;
        resistances = new Dictionary<DamageType, float>();
        foreach (DamageType type in System.Enum.GetValues(typeof(DamageType)))
        {
            resistances[type] = 0f;
        }
        passives = new List<PassiveSkill>();

        foreach (var passive in character.passives)
        {
            PassiveSkill instance = Object.Instantiate(passive);
            instance.owner = this;
            passives.Add(instance);
        }
        equipment = new List<Equipment>();

        foreach (var item in character.equipment)
        {
        Equipment instance = Object.Instantiate(item);
        instance.owner = this;
        equipment.Add(instance);
        }   
        hasActed = false;
    }

    public int GetModifiedStat(StatType stat)
    {
    int value;

    switch (stat)
    {
        case StatType.Strength: value = baseStrength; break;
        case StatType.Magic: value = baseMagic; break;
        case StatType.Defense: value = baseDefense; break;
        case StatType.Resistance: value = baseResistance; break;
        case StatType.Speed: value = baseSpeed; break;
        case StatType.Skill: value = baseSkill; break;
        case StatType.Luck: value = baseLuck; break;
        case StatType.Move: value = baseMove; break;
        case StatType.MaxHP: value = baseMaxHP; break;
        case StatType.MaxSP: value = baseMaxSP; break;
        default: return 0;
    }

    //Debug.Log($"Requested combat stat: {stat}, base value is {value}");

    StatContext ctx = new StatContext(this, stat, value);
    BattleManager.Instance.modifierManager.ModifyStat(ctx);
    BattleManager.Instance.modifierManager.Broadcast(HookType.ModifyStat, ctx);

    return Mathf.RoundToInt(ctx.GetFinal());
    }

    public float GetModifiedCombatStat(StatType stat)
    {
    float value;

    switch (stat)
    {
        case StatType.Accuracy: value = (GetModifiedStat(StatType.Skill)*1.5f)+GetModifiedStat(StatType.Luck); break;
        case StatType.Evasion: value = GetModifiedStat(StatType.Speed)+(GetModifiedStat(StatType.Skill)/2f); break;
        case StatType.CritChance: value = (GetModifiedStat(StatType.Skill)/2f)+GetModifiedStat(StatType.Luck); break;
        case StatType.CritAvoid: value = GetModifiedStat(StatType.Luck); break;
        case StatType.ActionSpeed: value = GetModifiedStat(StatType.Move)+(GetModifiedStat(StatType.Speed)/2); break;
        default: return 0;
    }
    //Debug.Log($"Requested combat stat: {stat}, base value is {value}");

    CombatStatContext ctx = new CombatStatContext(this, stat, value);
    BattleManager.Instance.modifierManager.ModifyCombatStat(ctx);
    BattleManager.Instance.modifierManager.Broadcast(HookType.ModifyCombatStat, ctx);

    return ctx.value;
    }

    public float GetResistance(DamageType type)
    {
    if (resistances.TryGetValue(type, out float value))
        return value;

    return 0f;
    }

    public CostContext GetFinalCost(Skill skill)
{
    CostContext ctx =
        new CostContext(this, skill);

    BattleManager.Instance.modifierManager.Broadcast(
        HookType.ModifySkillCost,
        ctx
    );

    ctx.finalSPCost =
    Mathf.RoundToInt(
        (skill.spCost + ctx.baseSPMod)
        * (1+ctx.spMultiplier)
    )
    + ctx.finalSPMod;

    ctx.finalTPCost =
        skill.tpCost + ctx.tpMod;

    if (ctx.noSPCost)
        ctx.finalSPCost = 0;

    if (ctx.noTPCost)
        ctx.finalTPCost = 0;

    ctx.finalSPCost = Mathf.Max(0, ctx.finalSPCost);
    ctx.finalTPCost = Mathf.Max(0, ctx.finalTPCost);
    return ctx;
}



    public float HPPercent
{
    get
    {
        if (GetModifiedStat(StatType.MaxHP) <= 0) return 0f;
        return (float)currentHP / GetModifiedStat(StatType.MaxHP);
    }
}

    public List<CombatModifier> GetAllModifiers()
    {
    List<CombatModifier> all = new List<CombatModifier>();
    all.AddRange(statusEffects);
    all.AddRange(passives);
    all.AddRange(equipment);
    return all;
    }

    public void TakeDamage(DamageContext ctx, SkillContext skillctx = null)
{
    
    if(ctx.denied)
        {
            skillctx.lastAttackDamage = 0;
            BattleManager.Instance.AddMessage($"{ctx.attacker.character.characterName}'s attack was denied");
            return;
        }
    if (ctx.dodged)
        {
            skillctx.lastAttackDamage = 0;
            BattleManager.Instance.AddMessage($"{ctx.target.character.characterName} dodged {ctx.attacker.character.characterName}'s attack!");
            BattleManager.Instance.modifierManager.Broadcast(HookType.OnMiss, ctx);
            return;
        }
    
    bool wasAlive = IsAlive();
    
    int blocked = Mathf.Min(currentShield, ctx.finalDamage);
    BattleManager.Instance.modifierManager.Broadcast(HookType.BeforeDamage, ctx);
    ctx.blockedDamage+=blocked;
    currentShield-= blocked;
    if(currentShield <= 0)
        {
            ShieldEnd();
        }
    //applies damage
    
    if(ctx.attacker != ctx.target){
        if(ctx.blockedDamage >0)
            {
                BattleManager.Instance.AddMessage($"{character.characterName} blocked"
                +$" {ctx.blockedDamage} damage and took {ctx.finalDamage-ctx.blockedDamage} from {ctx.attacker.character.characterName}");
                
            }
            else{
    BattleManager.Instance.AddMessage($"{ctx.attacker.character.characterName} dealt"
        + $" {ctx.finalDamage-ctx.blockedDamage} to {ctx.target.character.characterName}");
            }
    }
    currentHP -= ctx.finalDamage- ctx.blockedDamage;
    if (currentHP < 0)
        currentHP = 0;

    BattleManager.Instance.modifierManager.Broadcast(HookType.OnHit, ctx);
    
    bool wasKOd = wasAlive && !IsAlive();

    if(skillctx != null)
    {
        if(ctx.attacker != ctx.target){
        skillctx.lastAttackDamage =ctx.finalDamage;
        skillctx.hitCount++;
        skillctx.lastHit = true;


        if(ctx.critical)
        {
            BattleManager.Instance.AddMessage("Critical hit!");
            skillctx.critCount++;
        }
        }
        skillctx.lastCrit = ctx.critical;

        if(wasKOd)
        {
            skillctx.koCount++;
        }

        skillctx.lastKOd = wasKOd;
    }

    Debug.Log($"{this.character.characterName} has taken {ctx.finalDamage} from {ctx.attacker.character.characterName}'s {ctx.source}!");

    BattleManager.Instance.modifierManager.Broadcast(HookType.AfterDamage, ctx);

    if(ctx.critical)
        {
            BattleManager.Instance.modifierManager.Broadcast(HookType.OnCrit, ctx);
        }

    if (wasKOd)
        {
        Debug.Log($"{this.character.characterName} is down");
        BattleManager.Instance.AddMessage($"{ctx.target.character.characterName} was knocked out!");
        BattleManager.Instance.modifierManager.Broadcast(HookType.OnKill, ctx);
        if(removeOnDefeat)
                {
                    BattleManager.Instance.RemoveCombatant(this);
                }
        }
}

    public void RestoreHP(HealContext ctx, SkillContext skillctx = null)
    {
        int before = currentHP;
    currentHP += ctx.finalHeal;
    if(skillctx != null)
        {
            skillctx.lastHealCrit = ctx.critical;
            skillctx.lastHealAmount = ctx.finalHeal;
        }

    if (currentHP > GetModifiedStat(StatType.MaxHP))
        currentHP = GetModifiedStat(StatType.MaxHP);
    }

    public void SpendResources(Skill skill)
    {
        CostContext cost =
        GetFinalCost(skill);

        currentSP -= cost.finalSPCost;
        team.currentTP -= cost.finalTPCost;
    }

    public void GainResources(
    Combatant source,
    int SPamount,
    int TPamount,
    bool SPfixed = false,
    bool TPfixed = false)
    {

        int initialSP = SPamount;
        int initialTP = TPamount;
        int actualSP = SPamount;
        int actualTP = TPamount;
        ResourceContext ctx =
            new ResourceContext(
                source,
                this,
                SPamount,
                TPamount,
                SPfixed,
                TPfixed
            );

        BattleManager.Instance.modifierManager.Broadcast(
            HookType.ModifyResourceGain,
            ctx
        );

        if(ctx.spFixed)
        {
            currentSP += initialSP;
        }else
        {
            currentSP += ctx.finalSP;
            actualSP = ctx.finalSP;
        }
        if(ctx.tpFixed)
        {
            team.currentTP += initialTP;
        }
        else
        {
            team.currentTP += ctx.finalTP;
            actualTP = ctx.finalTP;
        }

        this.currentSP =
            Mathf.Clamp(
                currentSP,
                0,
                GetModifiedStat(StatType.MaxSP)
            );

        team.currentTP =
            Mathf.Clamp(
                team.currentTP,
                0,
                team.maxTP
            );
    }

    public void ModifyShield(ShieldContext shield)
    {
        bool shieldChanged = false;
        if(shield.finalShield >currentShield)
        {
            currentShield = shield.finalShield;
            shieldChanged = true;
        }
        if(shield.Duration > shieldDuration)
        {
            shieldDuration = shield.Duration;
            shieldChanged = true;
        }
        if(shieldChanged)
        {

            BattleManager.Instance.modifierManager.Broadcast(HookType.ShieldApplied, shield);
        }
    }

    public void TickShield()
    {
        if (currentShield <= 0)
        return;

        shieldDuration-=1;
        if(shieldDuration <=0)
        {
            ShieldEnd();
        }
    }

    public void ShieldEnd()
    {
        currentShield = 0;
        shieldDuration = 0;
        UnitContext unit = new UnitContext(this);
        BattleManager.Instance.battleUI.RefreshCombatHUD();
        BattleManager.Instance.modifierManager.Broadcast(HookType.ShieldEnd, unit);
    }
    public void ApplyStatus(StatusContext ctx)
    {
    ctx.status.owner = ctx.attacker;
    ctx.status.holder = this;
    StatusEffect exists = statusEffects.Find(s => s.Name == ctx.status.Name);

            if(exists != null)
            {
                bool refreshed = true;
                BattleManager.Instance.AddMessage($"{this.character.characterName}'s {ctx.status.Name} was refreshed");
                if (ctx.status.count > exists.count)
                {
                    exists.count = ctx.status.count;
                }

                // Update duration
                if (ctx.status.duration > exists.duration)
                {
                    exists.duration = ctx.status.duration;
                }

                if(refreshed)
                {
                    //Debug.Log($"Refreshed status {exists.Name} on {character.characterName}");
                    BattleManager.Instance.modifierManager.Broadcast(HookType.StatusRefreshed, ctx);
                }
                //Debug.Log($"status already present, New duration: {exists.duration}, New stack count: {exists.count}");
                //Debug.Log($"Statuses now: {this.statusEffects.Count}");
                return;
            }

            BattleManager.Instance.AddMessage($"{this.character.characterName} was given {ctx.status.Name}");
            statusEffects.Add(ctx.status);
            BattleManager.Instance.modifierManager.Broadcast(HookType.StatusApplied, ctx);
            //Debug.Log($"Statuses now: {this.statusEffects.Count}");

    }

    public void TickStatuses(DurationType currentTick)
    {
        foreach(var status in statusEffects)
        {
            if(status.durationType == currentTick)
            {
                status.duration--;
                if(status.duration <= 0)
            {
                status.IsExpired = true;
                //Debug.Log($"the {status.Name} status has expired");
            }
            }
        }
    }

    public void ClearStatuses()
    {
        foreach(var status in statusEffects.ToList())
        {
            if(status.IsExpired)
            {
                //broadcast for status removal here
                this.statusEffects.Remove(status);
            }
        }
    }
    public Skill ChooseSkill(BattleManager battle)
{
    Debug.Log($"{character.characterName}'s turn");
    if (IsPlayerControlled())
        return ChoosePlayerSkill(battle);

    return ChooseAISkill(battle);
}

    public List<Skill> GetAvailableSkills()
{
    return character.skills
        .Where(skill => CanUseSkill(skill))
        .ToList();
}

public bool CanUseSkill(Skill skill)
{
    CostContext cost =
    GetFinalCost(skill);
    if(currentSP < cost.finalSPCost)
        {
            Debug.Log($"{skill.name}'s sp cost too high, skill is not usable");
            return false;
        }
    if(team.currentTP < cost.finalTPCost)
        {
            Debug.Log($"{skill.name}'s tp cost too high, skill is not usable");
            return false;
        }
    //if (IsOnCooldown(skill))
    //    return false;

    //if (IsSilenced() && skill.HasTag(SkillTag.Spell))
      //  return false;

    return true;
}

private Skill ChoosePlayerSkill(BattleManager battle)
{
    return GetAvailableSkills().FirstOrDefault();
}

private Skill ChooseAISkill(BattleManager battle)
{
    var available = GetAvailableSkills();

    if (available.Count == 0){
        return null;
    }

    if (ai != null)
    {
        return ai.ChooseSkill(this, battle); // <-- only returns Skill
    }
    //Debug.Log("no ai present, picking at random");

    return available[Random.Range(0, available.Count)];
}

public List<Combatant> ChooseTargets(BattleManager battle, Skill skill)
{
    var validTargets = battle.GetValidTargets(this, skill);

    if (validTargets.Count == 0)
        return validTargets;

    // AI-controlled
    if (!isPlayerControlled && ai != null)
    {
        return ai.ChooseTargets(this, skill, validTargets);
    }

    // Player-controlled (temporary fallback)
    return validTargets;
}

    public bool IsAlive()
    {
    return currentHP > 0;
    }

    public bool IsAlly(Combatant b)
    {
        return this.IsPlayerControlled() == b.IsPlayerControlled();
    }
    public bool IsPlayerControlled()
    {
    return isPlayerControlled;
    }
}
