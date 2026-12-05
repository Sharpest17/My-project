using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;


public class MenuManager : MonoBehaviour
{
    public Transform SelectPanel;
    public Transform StatPanel;
    public Transform EquipPanel;
    public Transform InfoPanel;
    public GameObject SelectPrefab;
    public GameObject DisplayPrefab;
    public GameObject InfoPrefab;

    public Skill Equipped;
    public Skill Learned;

    public PassiveSkill equippedPassive;
    public PassiveSkill learnedPassive;

    public Equipment equippedEquipment;
    public Equipment storedEquipment;
    public List<Character> characters;
    void OnEnable()
    {
        StartMenu();
    }

    public void StartMenu()
    {
        ClearAll();
        GameObject ViewStats =
            Instantiate(SelectPrefab, SelectPanel);
        ViewStats.GetComponentInChildren<TMP_Text>().text = "View Stats";

        Button StatButton = ViewStats.GetComponent<Button>();
        StatButton.interactable = true;

        StatButton.onClick.AddListener(() =>
        {
            PartyStats();
        });
        GameObject ViewActives =
            Instantiate(SelectPrefab, SelectPanel);
        ViewActives.GetComponentInChildren<TMP_Text>().text = "View Actives";

        Button ActiveButton = ViewActives.GetComponent<Button>();
        ActiveButton.interactable = true;

        ActiveButton.onClick.AddListener(() =>
        {
            PartySkills();
        });
        GameObject ViewPassives =
            Instantiate(SelectPrefab, SelectPanel);
        ViewPassives.GetComponentInChildren<TMP_Text>().text = "View Passives";

        Button PassiveButton = ViewPassives.GetComponent<Button>();
        PassiveButton.interactable = true;

        PassiveButton.onClick.AddListener(() =>
        {
            PartyPassives();
        });
        GameObject ViewEquipment =
            Instantiate(SelectPrefab, SelectPanel);
        ViewEquipment.GetComponentInChildren<TMP_Text>().text = "View Equipment";

        Button EquipButton = ViewEquipment.GetComponent<Button>();
        EquipButton.interactable = true;

        EquipButton.onClick.AddListener(() =>
        {
            PartyEquipment();
        });
    }

    public void DisplayInfo(Skill skill)
    {
        ClearPanel(InfoPanel);
        GameObject InfoDisplay = Instantiate(InfoPrefab, InfoPanel);
        InfoDisplay.GetComponentInChildren<TMP_Text>().text = $"{skill.skillName}:<br>"+skill.skillTip;
    }

    public void DisplayInfo(CombatModifier modifier)
    {
        ClearPanel(InfoPanel);
        GameObject InfoDisplay = Instantiate(InfoPrefab, InfoPanel);
        InfoDisplay.GetComponentInChildren<TMP_Text>().text = $"{modifier.ModifierName}:<br>"+modifier.description;
    }

    public void DisplayInfo(StatType stat)
    {
        ClearPanel(InfoPanel);
        GameObject InfoDisplay = Instantiate(InfoPrefab, InfoPanel);
        InfoDisplay.GetComponentInChildren<TMP_Text>().text = $"{stat}: <br>"+StatInfo(stat);
    }

    public string StatInfo(StatType stat)
    {
        switch(stat)
        {
        case StatType.Strength: return "Affects the power of physical damage";
        case StatType.Magic: return "Affects the power of magic damage";
        case StatType.Defense: return "Reduces incoming physical damage";
        case StatType.Resistance: return "Reduces incoming magic damage";
        case StatType.Speed: return "Affects avoid and action speed";
        case StatType.Skill: return "Affects accuracy and evasion rate";
        case StatType.Luck: return "Affects accuracy, crit, and crit dodge rate";
        case StatType.Move: return "Solely affects action speed";
        case StatType.MaxHP: return "Max Health, when health reaches zero, the user cannot fight";
        case StatType.MaxSP: return "Max SP, sp (special points) are used for some skills";
        case StatType.Accuracy: return "Base hit rate, higher hit rates are harder to avoid";
        case StatType.Evasion: return "Base evasion rate, used to avoid attacks";
        case StatType.CritChance: return "Base crit chance, by default critical hits deal 50% more damage";
        case StatType.CritAvoid: return "Crit dodge rate, mitigates the chances of receiving critical hits";
        case StatType.ActionSpeed: return "Determines how frequently a character acts";
        default: return "";
        }
    }
    

    public void PartyStats()
    {
        ClearPanel(SelectPanel);
        characters = GameManager.Instance.playerParty;
        foreach(var character in characters)
        {
            Debug.Log($"{character.characterName}");
            GameObject button =
            Instantiate(SelectPrefab, SelectPanel);
        button.GetComponentInChildren<TMP_Text>().text = character.characterName;

        Button uiButton = button.GetComponent<Button>();
        uiButton.interactable = true;

        uiButton.onClick.AddListener(() =>
        {
            Debug.Log($"Selected {character.characterName}");
            ListStats(character);
        });
        }
        GameObject Return = Instantiate(SelectPrefab, SelectPanel);
        Return.GetComponentInChildren<TMP_Text>().text = "Return to Menu";

        Button returnButton = Return.GetComponent<Button>();
        returnButton.interactable = true;
        returnButton.onClick.AddListener(() =>
        {
            StartMenu();
        }
        );
    }

    public void ListStats(Character character)
    {
        ClearPanel(StatPanel);
        foreach (StatType stat in normalStats)
    {
        GameObject entry = Instantiate(DisplayPrefab, StatPanel);

        entry.GetComponentInChildren<TMP_Text>().text =
            $"{stat}: {character.GetModifiedStat(stat)}";
        
        Button infoButton = entry.GetComponent<Button>();
        infoButton.interactable = true;

        infoButton.onClick.AddListener(() =>
        {
            DisplayInfo(stat);
        });
    }

    foreach (StatType stat in combatStats)
    {
        GameObject entry = Instantiate(DisplayPrefab, StatPanel);

        entry.GetComponentInChildren<TMP_Text>().text =
            $"{stat}: {character.GetModifiedCombatStat(stat):0.##}";
        
        Button infoButton = entry.GetComponent<Button>();
        infoButton.interactable = true;

        infoButton.onClick.AddListener(() =>
        {
            DisplayInfo(stat);
        });
    }
        ClearPanel(EquipPanel);
        foreach(var skill in character.skills)
        {
            GameObject entry = Instantiate(DisplayPrefab, EquipPanel);

            entry.GetComponentInChildren<TMP_Text>().text =
            $"{skill.name}";
            Button infoButton = entry.GetComponent<Button>();
            infoButton.interactable = true;

            infoButton.onClick.AddListener(() =>
            {
            DisplayInfo(skill);
            });
        }
        foreach(var passive in character.passives)
        {
            GameObject entry = Instantiate(DisplayPrefab, EquipPanel);

            entry.GetComponentInChildren<TMP_Text>().text =
            $"{passive.name}";
            Button infoButton = entry.GetComponent<Button>();
            infoButton.interactable = true;

            infoButton.onClick.AddListener(() =>
            {
            DisplayInfo(passive);
            });
        }

    }

        public void PartySkills()
    {
        ClearPanel(SelectPanel);
        characters = GameManager.Instance.playerParty;
        foreach(var character in characters)
        {
            Debug.Log($"{character.characterName}");
            GameObject button =
            Instantiate(SelectPrefab, SelectPanel);
        button.GetComponentInChildren<TMP_Text>().text = character.characterName;

        Button uiButton = button.GetComponent<Button>();
        uiButton.interactable = true;

        uiButton.onClick.AddListener(() =>
        {
            Debug.Log($"Selected {character.characterName}");
            ListAllSkills(character);
        });
        }
        GameObject Return = Instantiate(SelectPrefab, SelectPanel);
        Return.GetComponentInChildren<TMP_Text>().text = "Return to Menu";

        Button returnButton = Return.GetComponent<Button>();
        returnButton.interactable = true;
        returnButton.onClick.AddListener(() =>
        {
            StartMenu();
        }
        );
    }

    public void ListAllSkills(Character character)
    {
        ClearPanel(StatPanel);
        ClearPanel(EquipPanel);
        Equipped = null;
        Learned = null;

        foreach(var skill in character.skills)
        {
            GameObject entry = Instantiate(DisplayPrefab, EquipPanel);

            entry.GetComponentInChildren<TMP_Text>().text =
            $"{skill.name}";
            Button uiButton = entry.GetComponent<Button>();
                uiButton.interactable = true;

                uiButton.onClick.AddListener(() =>
            {
            ActiveSwapPrompt(character, skill, true);
            DisplayInfo(skill);
            });
        }

        foreach(var skill in character.learnedSkills)
        {
            GameObject entry = Instantiate(DisplayPrefab, StatPanel);

            entry.GetComponentInChildren<TMP_Text>().text =
            $"{skill.name}";
            Button uiButton = entry.GetComponent<Button>();
                uiButton.interactable = true;

                uiButton.onClick.AddListener(() =>
            {
            ActiveSwapPrompt(character, skill, false);
            DisplayInfo(skill);
            });
        }
    }

    public void ActiveSwapPrompt(Character character, Skill skill, bool IsEquipped)
    {
        if(IsEquipped)
        {
            if(Equipped == skill)
            {
                Equipped = null;
            }
            else
            {
                Equipped = skill;
            }
        }
        else
        {
            if(Learned == skill)
            {
                Learned = null;
            }
            else
            {
                Learned = skill;
            }
        }
        if (Equipped != null && Learned != null)
{
    int equippedIndex = character.skills.IndexOf(Equipped);
    int learnedIndex = character.learnedSkills.IndexOf(Learned);

    if (equippedIndex != -1 && learnedIndex != -1)
    {
        character.skills[equippedIndex] = Learned;
        character.learnedSkills[learnedIndex] = Equipped;
    }

    Equipped = null;
    Learned = null;

    ListAllSkills(character);
    }
    }

    public void PartyPassives()
    {
        ClearPanel(SelectPanel);
        characters = GameManager.Instance.playerParty;
        foreach(var character in characters)
        {
            Debug.Log($"{character.characterName}");
            GameObject button =
            Instantiate(SelectPrefab, SelectPanel);
        button.GetComponentInChildren<TMP_Text>().text = character.characterName;

        Button uiButton = button.GetComponent<Button>();
        uiButton.interactable = true;

        uiButton.onClick.AddListener(() =>
        {
            Debug.Log($"Selected {character.characterName}");
            ListAllPassives(character);
        });
        }
        GameObject Return = Instantiate(SelectPrefab, SelectPanel);
        Return.GetComponentInChildren<TMP_Text>().text = "Return to Menu";

        Button returnButton = Return.GetComponent<Button>();
        returnButton.interactable = true;
        returnButton.onClick.AddListener(() =>
        {
            StartMenu();
        }
        );
    }

    public void ListAllPassives(Character character)
    {
        ClearPanel(StatPanel);
        ClearPanel(EquipPanel);
        equippedPassive = null;
        learnedPassive = null;

        foreach(var passive in character.passives)
        {
            GameObject entry = Instantiate(DisplayPrefab, EquipPanel);

            entry.GetComponentInChildren<TMP_Text>().text =
            $"{passive.name}";
            Button uiButton = entry.GetComponent<Button>();
                uiButton.interactable = true;

                uiButton.onClick.AddListener(() =>
            {
            ActiveSwapPrompt(character, passive, true);
            DisplayInfo(passive);
            });
        }

        foreach(var passive in character.learnedPassives)
        {
            GameObject entry = Instantiate(DisplayPrefab, StatPanel);

            entry.GetComponentInChildren<TMP_Text>().text =
            $"{passive.name}";
            Button uiButton = entry.GetComponent<Button>();
                uiButton.interactable = true;

                uiButton.onClick.AddListener(() =>
            {
            ActiveSwapPrompt(character, passive, false);
            DisplayInfo(passive);
            });
        }
    }

    public void ActiveSwapPrompt(Character character, PassiveSkill skill, bool IsEquipped)
    {
        if(IsEquipped)
        {
            if(equippedPassive == skill)
            {
                equippedPassive = null;
            }
            else
            {
                equippedPassive = skill;
            }
        }
        else
        {
            if(learnedPassive == skill)
            {
                learnedPassive = null;
            }
            else
            {
                learnedPassive = skill;
            }
        }
        if (equippedPassive != null && learnedPassive != null)
{
    int equippedIndex = character.passives.IndexOf(equippedPassive);
    int learnedIndex = character.learnedPassives.IndexOf(learnedPassive);

    if (equippedIndex != -1 && learnedIndex != -1)
    {
        character.passives[equippedIndex] = learnedPassive;
        character.learnedPassives[learnedIndex] = equippedPassive;
    }

    learnedPassive = null;
    equippedPassive = null;

    ListAllPassives(character);
    }
    }

    public void PartyEquipment()
    {
        ClearPanel(SelectPanel);
        characters = GameManager.Instance.playerParty;
        foreach(var character in characters)
        {
            Debug.Log($"{character.characterName}");
            GameObject button =
            Instantiate(SelectPrefab, SelectPanel);
        button.GetComponentInChildren<TMP_Text>().text = character.characterName;

        Button uiButton = button.GetComponent<Button>();
        uiButton.interactable = true;

        uiButton.onClick.AddListener(() =>
        {
            Debug.Log($"Selected {character.characterName}");
            ListAllEquipment(character);
        });
        }
        GameObject Return = Instantiate(SelectPrefab, SelectPanel);
        Return.GetComponentInChildren<TMP_Text>().text = "Return to Menu";

        Button returnButton = Return.GetComponent<Button>();
        returnButton.interactable = true;
        returnButton.onClick.AddListener(() =>
        {
            StartMenu();
        }
        );
    }

    public void ListAllEquipment(Character character)
    {
        ClearPanel(StatPanel);
        ClearPanel(EquipPanel);
        equippedEquipment = null;
        storedEquipment = null;

        foreach(var equipment in character.equipment)
        {
            GameObject entry = Instantiate(DisplayPrefab, EquipPanel);

            entry.GetComponentInChildren<TMP_Text>().text =
            $"{equipment.name}";
            Button uiButton = entry.GetComponent<Button>();
                uiButton.interactable = true;

                uiButton.onClick.AddListener(() =>
            {
            EquipmentSwapPrompt(character, equipment, true);
            DisplayInfo(equipment);
            });
        }

        foreach(var equipment in GameManager.Instance.partyEquipment)
        {
            GameObject entry = Instantiate(DisplayPrefab, StatPanel);

            entry.GetComponentInChildren<TMP_Text>().text =
            $"{equipment.name}";
            Button uiButton = entry.GetComponent<Button>();
                uiButton.interactable = true;

                uiButton.onClick.AddListener(() =>
            {
            EquipmentSwapPrompt(character, equipment, false);
            DisplayInfo(equipment);
            });
        }
    }

    public void EquipmentSwapPrompt(Character character, Equipment equipment, bool IsEquipped)
    {
        if(IsEquipped)
        {
            if(equippedEquipment == equipment)
            {
                equippedEquipment = null;
            }
            else
            {
                equippedEquipment = equipment;
            }
        }
        else
        {
            if(storedEquipment == equipment)
            {
                storedEquipment = null;
            }
            else
            {
                storedEquipment = equipment;
            }
        }
        if (equippedEquipment != null && storedEquipment != null)
{
    int equippedIndex = character.equipment.IndexOf(equippedEquipment);
    int learnedIndex = GameManager.Instance.partyEquipment.IndexOf(storedEquipment);

    if (equippedIndex != -1 && learnedIndex != -1)
    {
        character.equipment[equippedIndex] = storedEquipment;
        GameManager.Instance.partyEquipment[learnedIndex] = equippedEquipment;
    }

    storedEquipment = null;
    equippedEquipment = null;

    ListAllEquipment(character);
    }
    }

    public void EndMenu()
    {
        ClearPanel(SelectPanel);
        GameManager.Instance.EnterExploration();
        Debug.Log("Menu closed");
    }
    private void ClearPanel(Transform panel)
{
    foreach (Transform child in panel)
    {
        Destroy(child.gameObject);
    }
}

    private void ClearAll()
    {
        ClearPanel(SelectPanel);
        ClearPanel(StatPanel);
        ClearPanel(EquipPanel);
        ClearPanel(InfoPanel);
        Equipped = null;
        Learned = null;
        equippedPassive = null;
        learnedPassive = null;
        equippedEquipment = null;
        storedEquipment = null;

    }

    private StatType[] normalStats =
{
    StatType.MaxHP,
    StatType.MaxSP,
    StatType.Strength,
    StatType.Magic,
    StatType.Defense,
    StatType.Resistance,
    StatType.Speed,
    StatType.Skill,
    StatType.Luck,
    StatType.Move
};

private StatType[] combatStats =
{
    StatType.Accuracy,
    StatType.CritChance,
    StatType.Evasion,
    StatType.CritAvoid,
    StatType.ActionSpeed
};
}
