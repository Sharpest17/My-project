using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class BattleManager : MonoBehaviour
{
    public GameManager gameManager;
    public bool battleActive = false;
    public Combatant currentCombatant;

    public List<Team> teams = new List<Team>();
    private Skill pendingSkill;

    public BattleUI battleUI;
    public List<Combatant> combatants;
    public static BattleManager Instance;

    public ModifierManager modifierManager;

    public bool victory;

    int turnCount = 0;
    private float BaseActionCost = 1000f;
    public float BaseAVCost => BaseActionCost;

    public Queue<string> combatLog = new Queue<string>();
    
public void EndBattle(bool playersWon)
    {
        
        if (playersWon)
        {
        Debug.Log("Victory! Reward player.");
    }
        else
           {
        Debug.Log("Defeat! Return to last checkpoint.");
    }
    // Reset battle state if needed
        teams.Clear();
        battleUI.ClearCombatHUD();
        GameManager.Instance.EndEncounter(playersWon);
        currentCombatant = null;
        gameManager.EnterExploration();
    }

 void Awake()
    {
        Instance = this;
    }

/*public void SimulateBattle()
{
    // Create characters
    Character hero = new Character("Hero", true, 20, 10, 2, 11);
    Character warrior = new Character("Warrior", true, 30, 8, 3, 10);
    Character wizard = new Character("Wizard", false, 60, 5, 1, 9);
    Character cleric = new Character("Cleric", false, 60, 6, 2, 15);
    Character dummy = new Character("Dummy", false, 5, 0, 2, 5);

    hero.skills.Add(basic);
    hero.skills.Add(bigGuard);
    warrior.skills.Add(plagueStrike);
    wizard.skills.Add(bigGuard);
    wizard.skills.Add(fireBall);
    cleric.skills.Add(guard);
    cleric.skills.Add(basic);

    wizard.passives.Add(lifesteal);

        // Assign skills to the character
    // Wrap as combatants
    Combatant c1 = new Combatant(hero);
    Combatant c2 = new Combatant(warrior);
    Combatant c3 = new Combatant(wizard);
    Combatant c4 = new Combatant(cleric);
    Combatant c5 = new Combatant(dummy);

    c1.resistances[DamageType.Fire] = .5f;
    //c2.passives.Add(new TheBleeding());
    //c4.passives.Add(new LIvely());

    combatants = new List<Combatant> { c2, c1, c3, c4};

    //StartBattle();
}*/

public void StartBattle(
    List<Character> playerParty,
    Encounter encounter)
{
    combatants = new List<Combatant>();
    Team playerTeam = new Team("player team");
    Team enemyTeam = new Team("enemy team");

    teams.Add(playerTeam);
    teams.Add(enemyTeam);
    playerTeam.currentTP = 3;
    enemyTeam.currentTP = 3;

    foreach (var ally in playerParty)
    {
        combatants.Add(
            new Combatant(ally)
        );
    }

    foreach (var enemy in encounter.enemies)
    {
        combatants.Add(
            new Combatant(enemy)
        );
    }

    battleActive = true;

    modifierManager = new ModifierManager(combatants);

    foreach (var combatant in combatants)
{
    combatant.currentSP = combatant.GetModifiedStat(StatType.MaxSP);
    combatant.currentHP = combatant.GetModifiedStat(StatType.MaxHP);
    if(combatant.isPlayerControlled)
            {
                combatant.team = playerTeam;
            }
            else
            {
                combatant.team = enemyTeam;
            }

    Debug.Log($"{combatant.character.name} is currently on the {combatant.team.name}");
}
    foreach (var combatant in combatants)
{
    if (!combatant.isPlayerControlled)
    {
        combatant.ai = new EnemyAI(this, combatant.profile);
    }
}
    foreach (var combatant in combatants)
{
    combatant.actionValue = BaseActionCost;
}
    Debug.Log($"combatant count: {combatants.Count}");
    battleUI.SetupCombatHUD(combatants);
    battleUI.SetupTPHUD(teams);
    BattleContext ctx = new BattleContext(this);
    modifierManager.Broadcast(HookType.BattleStart,ctx);
    ProcessTurns();
}

public Combatant UnitEnters(Character character, float InitialAVPercent = 1f, bool removedOnDefeat = true)
{
        Combatant summoned = new Combatant(character);

    // Assign its team
    if(summoned.isPlayerControlled)
            {
                summoned.team = teams[0];
            }
            else
            {
                summoned.team = teams[1];
            }

    // Initialize resources
    summoned.removeOnDefeat = removedOnDefeat;
    summoned.currentHP = summoned.GetModifiedStat(StatType.MaxHP);
    summoned.currentSP = summoned.GetModifiedStat(StatType.MaxSP);
    summoned.actionValue = BaseActionCost*InitialAVPercent;

    modifierManager.Broadcast(HookType.UnitEnters, new UnitContext(summoned));

    combatants.Add(summoned);

    // Notify modifiers that a new unit has entered
    // (You'll want a corresponding UnitEnteredField hook.)

    // Update UI
    battleUI.RefreshCombatHUD();

    return summoned;
}

public void RemoveCombatant(Combatant target)
{
    if (!combatants.Contains(target))
        return;

    bool wasCurrentCombatant = currentCombatant == target;

    modifierManager.Broadcast(
        HookType.UnitRemoved,
        new UnitContext(target)
    );

    combatants.Remove(target);

    battleUI.SetupCombatHUD(combatants);

    if (wasCurrentCombatant)
    {
        ProcessTurns();
    }
}
public void AddMessage(string message)
{
    combatLog.Enqueue(message);
}
public void StartTurn(Combatant current)
{
    battleUI.UpdateTurnOrder(GetTurnOrder());
    currentCombatant = current;
    if (combatants.Count == 0)
        return;
    TurnContext ctx = new TurnContext(current, turnCount);
    modifierManager.Broadcast(HookType.TurnStart,ctx);
    turnCount++;
    current.TickStatuses(DurationType.TurnStart);
    current.TickShield();
    ClearAllStatuses();

    if (!current.IsAlive())
    {
        Debug.Log($"{current.character.characterName} is currently down, skipped");
        UseTurn(current);
        EndTurn(current);
        return;
    }

    //foreach (var c in combatants)
    //{
    //Debug.Log($"{c.character.characterName} AV: {c.actionValue}");
    //}

    if(ctx.cancelled){
        Debug.Log($"{current.character.characterName} cannot act.");
        UseTurn(current);
        EndTurn(current);
        return;
    }
    if(combatLog.Count >0)
        {
            battleUI.DisplayLogs();
            return;
        }

    Debug.Log("no messages, continue turn normally");
   ContinueTurn();
}
public void ContinueTurn()
    {
    Combatant current = currentCombatant;
         if (current.isPlayerControlled)
{
    battleUI.currentCombatant = current;
    battleUI.ShowSkills(current);
    return;
}

    Skill chosenSkill = current.ChooseSkill(this);

     if (chosenSkill == null)
    {
        Debug.Log("no skills available, what a dummy!");
        UseTurn(current);
        EndTurn(current);
        return;
    }

    List<Combatant> targets = current.ChooseTargets(this, chosenSkill);
    
    UseSkill(current, chosenSkill, targets);
    }

private void UseSkill(Combatant user, Skill skill, List<Combatant> targets)
{
    //user.SpendMana(skill.manaCost);
    //user.TriggerCooldown(skill);

    //modifierManager.Broadcast(HookType.SkillUsed, ctx);
    SkillContext skillCtx = new SkillContext(user, skill);

    modifierManager.Broadcast(HookType.UseSkill, skillCtx);

    skill.Use(user, targets, skillCtx);
    user.SpendResources(skill);
    modifierManager.Broadcast(HookType.SkillUsed, skillCtx);
    battleUI.RefreshCombatHUD();
    AddMessage($"{user.character.name}'s turn is done");
    Debug.Log($"current log count is {combatLog.Count}");
    UseTurn(user, skill.actionValueMultiplier);
    EndTurn(user);
}

public void TriggerSkill(Combatant user, Skill skill, List<Combatant> targets)
{

    SkillContext skillCtx = new SkillContext(user, skill);

    modifierManager.Broadcast(HookType.TriggerSkill, skillCtx);

    skill.Use(user, targets, skillCtx);

    modifierManager.Broadcast(HookType.SkillTriggered, skillCtx);
    battleUI.RefreshCombatHUD();
}

public void UseTurn(
    Combatant combatant,
    float multiplier = 1f)
{
    combatant.actionValue =
        BaseActionCost * multiplier;
}

public void EndTurn(Combatant combatant)
{
    TurnContext ctx = new TurnContext(combatant, turnCount);
    modifierManager.Broadcast(HookType.TurnEnd, ctx);
    combatant.TickStatuses(DurationType.TurnEnd);
    ClearAllStatuses();
    if (!battleActive)
        return;
    ProcessTurns();
}

public void AdvanceTurn()
{
    float smallestTicks = float.MaxValue;
    foreach (var combatant in combatants)
    {
      //  if (!combatant.IsAlive())
     //       continue;
        float ticksTilTurn = Mathf.Max(1, combatant.actionValue / combatant.GetModifiedCombatStat(StatType.ActionSpeed));
        Debug.Log($"{combatant.character.characterName}'s action speed is {combatant.GetModifiedCombatStat(StatType.ActionSpeed)}");
        if(ticksTilTurn <smallestTicks)
            {
                smallestTicks = ticksTilTurn;
            }
    }
    foreach(var combatant in combatants)
        {
            combatant.actionValue -= combatant.GetModifiedCombatStat(StatType.ActionSpeed)*smallestTicks;

            if (combatant.actionValue <= 0.01f)
            {
            combatant.actionValue = 0;
            }
        }
}

public void ProcessTurns()
{
    foreach (var combatant in combatants)
        {
            Debug.Log($"{combatant.character.characterName} av is {combatant.actionValue}");
        }
    AdvanceTurn();
    foreach (var combatant in combatants)
        {
            Debug.Log($"{combatant.character.characterName} av is {combatant.actionValue}");
        }
    
    foreach (var combatant in combatants)
    {
        if (combatant.actionValue <= 0)
        {
            StartTurn(combatant);
            return;
        }
    }
}

public List<TicksTilTurn> GetTurnOrder()
    {
        List<TicksTilTurn> turnOrder = new List<TicksTilTurn>();

        foreach (Combatant combatant in combatants)
    {
        float actionSpeed =
            combatant.GetModifiedCombatStat(StatType.ActionSpeed);

        float ticksRemaining = actionSpeed > 0
            ? combatant.actionValue / actionSpeed
            : float.MaxValue;

        turnOrder.Add(new TicksTilTurn(combatant, ticksRemaining));
    }

    return turnOrder
        .OrderBy(entry => entry.ticksRemaining)
        .ToList();
    }


public void ClearAllStatuses()
    {
        foreach(var combatant in combatants)
        {
            combatant.ClearStatuses();
        }
    }

    public bool CheckBattleEnd()
{
    if (!battleActive)
        return true;
        
    bool anyPlayersAlive =
        combatants.Any(c =>
            c.IsPlayerControlled() &&
            c.IsAlive());

    bool anyEnemiesAlive =
        combatants.Any(c =>
            !c.IsPlayerControlled() &&
            c.IsAlive());

    if (!anyPlayersAlive || !anyEnemiesAlive)
    {
        battleActive = false;

        bool playersWon = anyPlayersAlive;
        victory = anyPlayersAlive;
        if(playersWon)
        {
            AddMessage("victory!");
        }
            else
            {
                AddMessage("defeat...");
            }
        BattleContext ctx = new BattleContext(this);
        modifierManager.Broadcast(HookType.BattleEnd,ctx);
        return true;
    }
    return false;
}

    public void OnSkillSelected(Skill skill)
{
    pendingSkill = skill;

    var targets =
        GetValidTargets(
            currentCombatant,
            skill
        );
    battleUI.ShowTargets(skill, targets, skill.targetType);
   /* switch(skill.targetType)
    {
        case TargetType.SingleEnemy:
        case TargetType.SingleAlly:
        case TargetType.DeadAlly:
            battleUI.ShowTargets(targets);
            break;
            default:
            battleUI.ConfirmSkill();
            UseSkill(
                currentCombatant,
                pendingSkill,
                targets
            );
            break;
    }*/

}

    public void OnTargetsSelected(
    List<Combatant> targets)
{
    Skill skilltoUse = pendingSkill;
    pendingSkill = null;
    UseSkill(
        currentCombatant,
        skilltoUse,
        targets
    );
}


    public List<Combatant> GetValidTargets(Combatant user, Skill skill)
    {
        List<Combatant> targets = new List<Combatant>();
        switch (skill.targetType)
    {
        case TargetType.SingleEnemy:
        {
                        targets.AddRange(GetAllAliveEnemies(user));
            break;
        }

        case TargetType.AllEnemies:
        {
            targets.AddRange(GetAllAliveEnemies(user));
            break;
        }

        case TargetType.SingleAlly:
        {
            
                        targets.AddRange(GetAllAliveAllies(user));
            break;
        }

        case TargetType.Self:
        {
            targets.Add(user);
            break;
        }

        case TargetType.RandomEnemy:
        {
            Combatant enemy = GetRandomAliveEnemy(user);
            if (enemy != null)
                targets.Add(enemy);
            break;
        }

        case TargetType.RandomAlly:
        {
            Combatant ally = GetRandomAliveAlly(user);
            if (ally != null)
                targets.Add(ally);
            break;
        }

        case TargetType.AllAllies:
        {
            targets.AddRange(GetAllAliveAllies(user));
            break;
        }

        case TargetType.DeadAlly:
        {
            targets.AddRange(GetDeadAllies(user));
            break;
        }   

        case TargetType.AnyAlive:
        {
            targets.AddRange(GetAnyAlive(user));    
            break;   
        }
        case TargetType.AllAlive:
        {
            targets.AddRange(GetAnyAlive(user));     
            break;  
        }
        case TargetType.Any:
        {
            targets.AddRange(combatants);
            break;
        }
        case TargetType.All:
        {
            targets.AddRange(combatants);
            break;
        }
    }

    TargetingContext ctx =
    new TargetingContext(
        user,
        skill,
        targets
    );
    List <Combatant> originalTargets = new List<Combatant>(ctx.validTargets);

modifierManager.Broadcast(
    HookType.ModifyTargets,
    ctx
);
    
    
    if(ctx.cancelled)
        {
            return originalTargets;
        }
    if(ctx.forcedTargets.Count >0)
        {
            return ctx.forcedTargets;
        }
    if(ctx.validTargets.Count > 0)
        {
            return ctx.validTargets;
        }
            return ctx.hiddenTargets;
    }

    public Combatant GetFirstAliveEnemy(Combatant user)
    {
    return combatants.Find(c => 
        c.IsAlive() && !c.IsAlly(user));
    }

    public List<Combatant> GetAllAliveEnemies(Combatant user)
    {
    return combatants.FindAll(c => 
        c.IsAlive() && !c.IsAlly(user));
    }

    public Combatant GetFirstAliveAlly(Combatant user)
    {
    return combatants.Find(c => 
        c.IsAlive() && c.IsAlly(user));
    }

    public Combatant GetRandomAliveEnemy(Combatant user)
    {
    List<Combatant> enemies = GetAllAliveEnemies(user);

    if (enemies.Count == 0)
        return null;

    return enemies[UnityEngine.Random.Range(0, enemies.Count)];
    }

    public Combatant GetRandomAliveAlly(Combatant user)
    {
    List<Combatant> allies = GetAllAliveAllies(user);

    if (allies.Count == 0)
        return null;

    return allies[UnityEngine.Random.Range(0, allies.Count)];
    }

    public List<Combatant> GetAllAliveAllies(Combatant user)
    {
    return combatants.FindAll(c =>
        c.IsAlive() && c.IsAlly(user));
    }
    public List<Combatant> GetDeadAllies(Combatant user)
{
    return combatants.FindAll(c =>
        !c.IsAlive() &&
        c.IsAlly(user));
}
    public List<Combatant> GetAnyAlive(Combatant user)
    {
        return combatants.FindAll(c => c.IsAlive());
    }

}
