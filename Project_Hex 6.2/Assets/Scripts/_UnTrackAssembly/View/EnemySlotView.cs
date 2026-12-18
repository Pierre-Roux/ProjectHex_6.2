using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using FMODUnity;
using TMPro;
using UnityEngine;

public class EnemySlotView : MonoBehaviour
{
    [SerializeField] public GameObject WrapperGM;
    [SerializeField] public List<Effect> PossibleIntent;
    [SerializeField] public EnemyPermanentData PermanentData;
    [SerializeField] public TMP_Text LifeText;
    [SerializeField] public TMP_Text PowerText;
    [SerializeField] TMP_Text ArmorText;
    [SerializeField] public SpriteRenderer LockLogo;
    [SerializeField] public SpriteRenderer spriteRenderer;
    [SerializeField] public UniversalVisualEffects UniVisualEffect;
    [SerializeField] SpriteRenderer AuraSpriteRenderer;
    [SerializeField] public GameObject ShieldVisual;
    [SerializeField] public GameObject PropertiesLogoDisplay;
    [HideInInspector] public FixedSpriteLayout PropertiesFixedSpriteLayout;
    [SerializeField] public GameObject IntentLogoDisplay;
    [HideInInspector] public FixedSpriteLayout IntentFixedSpriteLayout;
    
    [SerializeField] public bool UnShieldable;

    [SerializeField] public EventReference DieSound;
    [SerializeField] public EventReference BeingDamageSound;
    [SerializeField] public EventReference BeingDamageOnArmorSound;
    [SerializeField] public EventReference ArmorBreakSound;
    [SerializeField] public EventReference CollateralSound;
    [SerializeField] public EventReference BeingHealSound;
    [SerializeField] public EventReference BeingArmorSound;
    [SerializeField] public EventReference BeingShieldSound;
    [SerializeField] public EventReference LoseShieldSound;
    [SerializeField] public EventReference GainPowerSound;
    [SerializeField] public EventReference LosePowerSound;
    [SerializeField] public EventReference TakeLifeLossSound;
    [SerializeField] public EventReference BuffLifeSound;
    [SerializeField] public EventReference DebuffLifeSound;
    [SerializeField] public EventReference ActivateSound;
    [SerializeField] public EventReference SelectedSound;
    [SerializeField] public EventReference UnSelectedSound;

    [HideInInspector] public Effect IntentAction;
    [HideInInspector] public int currentLife { get; set; }
    [HideInInspector] public int currentPower { get; set; }
    [HideInInspector] public int currentArmor { get; set; }
    [HideInInspector] public int currentRiposte { get; set; }
    [HideInInspector] public int MaxRiposte { get; set; }
    [HideInInspector] public int MaxLife { get; set; }
    [HideInInspector] public bool IsCore { get; set; }
    [HideInInspector] public bool IsDead = false;
    [HideInInspector] public bool IsVirtualDead = false;
    [HideInInspector] public PermanentView VirtualTarget = null;
    [HideInInspector] public bool AsGoodTarget = false;
    [HideInInspector] public int VirtualHP = 0;
    [SerializeField] public bool TargetLocked = false;
    [HideInInspector] public Vector3 InitialPosition { get; set; }
    [HideInInspector] public int BonusPower { get; set; }
    [HideInInspector] public int BonusLife { get; set; }
    [HideInInspector] public bool Banish;

    [HideInInspector] public List<PermanentView> PlayerShielder = new();
    [HideInInspector] public List<EnemySlotView> EnemyShielder = new();
    [HideInInspector] public List<PermanentView> PlayerShielded = new();
    [HideInInspector] public List<EnemySlotView> EnemyShielded = new();

    [HideInInspector] public bool UnTargetable;
    [HideInInspector] public bool Shielded;

    [HideInInspector] public bool RDMSequence;
    [HideInInspector] public List<string> IntentSequence = new List<string>();
    [HideInInspector] public bool LoopingSequence;
    [HideInInspector] public int sequenceIndex = 0;

    [HideInInspector] public List<GameAction> AffectedGA = new List<GameAction>();
    [HideInInspector] public List<KeyWord> KeyWords = new List<KeyWord>();
    [HideInInspector] public CounterModel InternCounters = new();
    [HideInInspector] public List<Effect> ToggleableEffects = new();

    [HideInInspector] private CombatSystem combatSystem;

    public void setup()
    {
        combatSystem = CombatSystem.Instance;
        KeyWords = PermanentData.KeyWords
            .Select(k => new KeyWord
            {
                keyWordType = k.keyWordType,
                keyWordValue = k.keyWordValue
            })
            .ToList();
        InternCounters.ClearAll();
        PossibleIntent = PermanentData.PossibleIntent;

        Banish = PermanentData.Banish;

        spriteRenderer.sprite = PermanentData.PermanentImage;
        UniVisualEffect.spriteRenderer = spriteRenderer;
        UpdatePower();
        currentLife = PermanentData.Life;
        UpdateMaxLife();
        currentLife = MaxLife;
        UpdateLifeText();
        currentArmor = PermanentData.Armor;
        UpdateArmorText();
        MaxRiposte = currentRiposte = PermanentData.NbRiposte;
        IsCore = PermanentData.IsCore;
        ShieldVisual.SetActive(false);
        RDMSequence = PermanentData.RDMSequence;
        IntentSequence = PermanentData.IntentSequence;
        LoopingSequence = PermanentData.LoopingSequence;
        deactivateAuraVisual();

        var WardKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.Ward);
        if (WardKeyword != null)
        {
            KeyWord keyWord = new(KeyWordType.UnShieldable, 0);
            KeyWords.Add(keyWord);
            UnShieldable = true;
        }

        var UnTargetableKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.UnTargetable);
        if (UnTargetableKeyword != null)
        {
            UnTargetable = true;
        }

        if (IsCore)
        {
            KeyWord keyWord = new(KeyWordType.Core, 0);
            KeyWords.Add(keyWord);
        }

        // Gestion des logos
        PropertiesFixedSpriteLayout = PropertiesLogoDisplay.GetComponent<FixedSpriteLayout>();
        IntentFixedSpriteLayout = IntentLogoDisplay.GetComponent<FixedSpriteLayout>();

        Transform parent = PropertiesLogoDisplay.transform;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
        parent = IntentLogoDisplay.transform;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }


        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsDeathTrigger())
            {
                IconCreator.Instance.CreateIcon(0,"DeathTrigger", PropertiesLogoDisplay.transform);
                break;
            }
        }

        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsSacTrigger())
            {
                IconCreator.Instance.CreateIcon(0,"SacTrigger", PropertiesLogoDisplay.transform);
                break;
            }
        }

        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsOnSelfDamagedTrigger())
            {
                //IconCreator.Instance.CreateIcon(0,"OnSelfDamageTrigger", PropertiesLogoDisplay.transform);
                break;
            }
        }

        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsDynamicTargeting())
            {
                IconCreator.Instance.CreateIcon(0,"DynamicTargeting", PropertiesLogoDisplay.transform);
            }
        }

        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsHealSelf())
            {
                IconCreator.Instance.CreateIcon(0,"HealSelf", PropertiesLogoDisplay.transform);
            }
        }

        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsThornsEffect())
            {
                IconCreator.Instance.CreateIcon(0,"Thorns", PropertiesLogoDisplay.transform);
            }
        }

        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsPingEffect())
            {
                IconCreator.Instance.CreateIcon(0,"Ping", PropertiesLogoDisplay.transform);
            }
        }

        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsTaxEffect())
            {
                IconCreator.Instance.CreateIcon(0,"Tax", PropertiesLogoDisplay.transform);
            }
        }

        foreach (Effect effect in PossibleIntent)
        {
            if (effect.ContainsScalingEffect())
            {
                IconCreator.Instance.CreateIcon(0,"Scaling", PropertiesLogoDisplay.transform);
            }
        }

        if (PlayerShielded.Count > 0 || EnemyShielded.Count > 0)
        {
            IconCreator.Instance.CreateIcon(0,"Warding", PropertiesLogoDisplay.transform);
        }

        var WardbreakKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.Collateral);
        if (WardbreakKeyword != null)
        {
            IconCreator.Instance.CreateIcon(0,"WardBreak", PropertiesLogoDisplay.transform);
        }

        var RangeKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.Range);
        if (RangeKeyword != null)
        {
            IconCreator.Instance.CreateIcon(0,"Ranged", PropertiesLogoDisplay.transform);
        }

        var DecayKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.Decay);
        if (DecayKeyword != null)
        {
            IconCreator.Instance.CreateIcon(DecayKeyword.keyWordValue,"Decay", PropertiesLogoDisplay.transform);
        }

        var SupportKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support);
        if (MaxRiposte != 1 && !IsCore && SupportKeyword == null)
        {
            IconCreator.Instance.CreateIcon(MaxRiposte,"Ripost", PropertiesLogoDisplay.transform);
        }

        if (IntentFixedSpriteLayout != null)
        {
            StartCoroutine(IntentFixedSpriteLayout.RefreshLayout());
        }
        if (PropertiesFixedSpriteLayout != null)
        {
            StartCoroutine(PropertiesFixedSpriteLayout.RefreshLayout());
        }

        UpdateLockLogo(false);
        UpdateInertVisual();

        // Gestion de l'affichage des textes
        bool HasPower = true;
        SupportKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support);
        if (SupportKeyword != null)
        {
            HasPower = false;
        }
        /*foreach (Effect effect in PossibleIntent)
        {
            if (ContainsPowerBasedDamage(effect))
            {
                HasPower = true;
                break;
            }
        }*/
        if (HasPower && !IsCore)
        {
            PowerText.gameObject.SetActive(true);
        }
        else
        {
            PowerText.gameObject.SetActive(false);
            LifeText.transform.localPosition = new Vector3(0, -0.2f, 0);
        }
        if (currentArmor > 0)
        {
            ArmorText.gameObject.SetActive(true);
        }
        else
        {
            ArmorText.gameObject.SetActive(false);
        }

        //Audio
        if (AudioManager.Instance.IsValid(PermanentData.DieSound)) DieSound = PermanentData.DieSound;
        if (AudioManager.Instance.IsValid(PermanentData.BeingDamageSound)) BeingDamageSound = PermanentData.BeingDamageSound;
        if (AudioManager.Instance.IsValid(PermanentData.BeingDamageOnArmorSound)) BeingDamageOnArmorSound = PermanentData.BeingDamageOnArmorSound;
        if (AudioManager.Instance.IsValid(PermanentData.ArmorBreakSound)) ArmorBreakSound = PermanentData.ArmorBreakSound;
        if (AudioManager.Instance.IsValid(PermanentData.CollateralSound)) CollateralSound = PermanentData.CollateralSound;
        if (AudioManager.Instance.IsValid(PermanentData.BeingArmorSound)) BeingArmorSound = PermanentData.BeingArmorSound;
        if (AudioManager.Instance.IsValid(PermanentData.BeingHealSound)) BeingHealSound = PermanentData.BeingHealSound;
        if (AudioManager.Instance.IsValid(PermanentData.BeingShieldSound)) BeingShieldSound = PermanentData.BeingShieldSound;
        if (AudioManager.Instance.IsValid(PermanentData.LoseShieldSound)) LoseShieldSound = PermanentData.LoseShieldSound;
        if (AudioManager.Instance.IsValid(PermanentData.GainPowerSound)) GainPowerSound = PermanentData.GainPowerSound;
        if (AudioManager.Instance.IsValid(PermanentData.LosePowerSound)) LosePowerSound = PermanentData.LosePowerSound;
        if (AudioManager.Instance.IsValid(PermanentData.TakeLifeLossSound)) TakeLifeLossSound = PermanentData.TakeLifeLossSound;
        if (AudioManager.Instance.IsValid(PermanentData.BuffLifeSound)) BuffLifeSound = PermanentData.BuffLifeSound;
        if (AudioManager.Instance.IsValid(PermanentData.DebuffLifeSound)) DebuffLifeSound = PermanentData.DebuffLifeSound;
        if (AudioManager.Instance.IsValid(PermanentData.ActivateSound)) ActivateSound = PermanentData.ActivateSound;
        if (AudioManager.Instance.IsValid(PermanentData.SelectedSound)) SelectedSound = PermanentData.SelectedSound;
        if (AudioManager.Instance.IsValid(PermanentData.UnSelectedSound)) UnSelectedSound = PermanentData.UnSelectedSound;

        UpdateIntent();
    }

    public void UpdateInertVisual()
    {
        var InertKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.Inert);
        if (InertKeyword != null)
        {
            UniVisualEffect.SetInert(0.3f);
        }
        else
        {
            UniVisualEffect.SetInert(0f);
        }
    }

    private bool ContainsPowerBasedDamage(Effect effect)
    {
        if (effect is DealDamageEffect dealDamageEffect)
        {
            return dealDamageEffect.powerBased;
        }

        if (effect is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (ContainsPowerBasedDamage(childEffect))
                    return true;
            }
        }

        if (effect is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (ContainsPowerBasedDamage(childEffect))
                    return true;
            }
        }

        return false;
    }

    private void OnEnable()
    {
        if (CombatSystem.Instance != null)
        {
            CombatSystem.Instance.PassivesChanged += UpdatePower;
            CombatSystem.Instance.PassivesChanged += UpdateMaxLife;
        }
    }

    private void OnDisable()
    {
        if (CombatSystem.Instance != null)
        {
            CombatSystem.Instance.PassivesChanged -= UpdatePower;
            CombatSystem.Instance.PassivesChanged -= UpdateMaxLife;
        }
    }

    private void UpdatePower()
    {
        if (PermanentData == null) return;
        int oldPower = currentPower;
        CalculateBonusPower();
        currentPower = PermanentData.Power + BonusPower;

        if (currentPower > oldPower)
        {
            EventInfo eventInfo = new EventInfo(Events.WhenPermaGainParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Power);
            TriggerEventGA triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Power);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);
        }
        else if (oldPower > currentPower)
        {
            EventInfo eventInfo = new EventInfo(Events.WhenPermaLoseParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Power);
            TriggerEventGA triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Power);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);            
        }

        UpdatePowerText();
    }

    public void SetPosition(Vector3 pos)
    {
        InitialPosition = pos;
    }
    
    public void UpdateArmorText()
    {
        ArmorText.text = Mathf.Max(0, currentArmor).ToString();
        if (currentArmor > 0)
        {
            ArmorText.gameObject.SetActive(true);
        }
        else
        {
            ArmorText.gameObject.SetActive(false);
        }
    }

    public void UpdateLifeText()
    {
        LifeText.text = Mathf.Max(0,currentLife).ToString();
    }

    public void UpdatePowerText()
    {
        PowerText.text = Mathf.Max(0,currentPower).ToString();
    }

    public void UpdateIntent()
    {
        if (PossibleIntent.Count <= 0)
        {
            return;
        } 

        // Suppress logo
        Transform parent = IntentLogoDisplay.transform;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }

        Effect selectedEffect = null;

        if (RDMSequence)
        {
            List<Effect> valid = PossibleIntent.FindAll(e =>  e.EventInfos[0].Events == Events.EnemyTurn);

            if (valid.Count > 0)
            {
                selectedEffect = valid[UnityEngine.Random.Range(0, valid.Count)];
            }
        }
        else
        {
            if (IntentSequence.Count == 0)
            {
                // Suppress logo
                parent = IntentLogoDisplay.transform;
                for (int i = parent.childCount - 1; i >= 0; i--)
                {
                    Destroy(parent.GetChild(i).gameObject);
                }
                return;
            }

            Debug.Log(this.PermanentData.Title + " est à la sequence " + sequenceIndex + " il y a " + IntentSequence.Count + " sequence");
            if (sequenceIndex >= IntentSequence.Count)
            {
                if (LoopingSequence)
                    sequenceIndex = 0;
                else
                {
                    // Suppress logo
                    parent = IntentLogoDisplay.transform;
                    for (int i = parent.childCount - 1; i >= 0; i--)
                    {
                        Destroy(parent.GetChild(i).gameObject);
                    }
                    return;
                }
            }

            string currentKey = IntentSequence[sequenceIndex];
            if (currentKey != "")
            {
                for (int i = 0; i < PossibleIntent.Count; i++)
                {
                    for (int y = 0; y < PossibleIntent[i].EventInfos.Count; y++)
                    {
                        if (PossibleIntent[i].EventInfos[y].Events == Events.EnemyTurn ||PossibleIntent[i].EventInfos[y].Events == Events.EndTurn ||  PossibleIntent[i].EventInfos[y].Events == Events.StartTurn && PossibleIntent[i].number == currentKey)
                        {
                            selectedEffect = PossibleIntent[i];
                        }                        
                    }
                }

                if (selectedEffect == null)
                {
                    Debug.LogWarning($"No matching Effect with number '{currentKey}' in {name}");
                }
            }
            sequenceIndex++;
        }

        var InertKeyword = KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.Inert);
        if (selectedEffect != null)
        {
            IntentAction = selectedEffect.Clone();
            selectedEffect.CopyEnemyDataTo(IntentAction);
            if (IntentAction is EffectGroup)
            {
                IntentAction.Actionner = this.gameObject;
                EffectGroup group = (EffectGroup)IntentAction;
                foreach (var Effect in group.EffectGroups)
                {
                    Effect.Actionner = this.gameObject;
                }
                if (InertKeyword == null)
                {
                    UpdateIntentLogo(selectedEffect); 
                }
                else
                {
                    UpdateIntentLogo(null); 
                }
            }
            else
            {
                IntentAction.Actionner = this.gameObject;
                if (InertKeyword == null)
                {
                    UpdateIntentLogo(selectedEffect);      
                }          
                else
                {
                    UpdateIntentLogo(null); 
                }
            }                
        }
        else
        {
            IntentAction = null;
        }
    }

    public void UpdateLockLogo(bool active)
    {
        if (active)
        {
            LockLogo.gameObject.SetActive(true);
        }
        else
        {
            LockLogo.gameObject.SetActive(false);
        }
    }

    public void UpdateIntentLogoColor(bool Lock)
    {
        if (Lock)
        {
            List<SpriteRenderer> Logos = new List<SpriteRenderer>();
            Transform parent = IntentLogoDisplay.transform;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Logos.Add(parent.GetChild(i).gameObject.GetComponent<SpriteRenderer>());
            }
            foreach (SpriteRenderer Logo in Logos)
            {
                Logo.color = Color.red;
            }
        }
        else
        {
            List<SpriteRenderer> Logos = new List<SpriteRenderer>();
            Transform parent = IntentLogoDisplay.transform;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Logos.Add(parent.GetChild(i).gameObject.GetComponent<SpriteRenderer>());
            }
            foreach (SpriteRenderer Logo in Logos)
            {
                Logo.color = Color.orange;
            }
        }
    }

    public void UpdateIntentLogo(Effect selectedEffect)
    {
        if (selectedEffect == null)
        {
            // Suppress logo
            Transform parent = IntentLogoDisplay.transform;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Destroy(parent.GetChild(i).gameObject);
            }
            return;
        } 

        string stringkey = "";
        switch (selectedEffect)
        {
            case DealDamageEffect dmg:
                if (dmg.targetModeInfo.targetMode == TargetMode.All)
                {
                    stringkey = "DamageAOE";
                }
                else if (dmg.MultiHit > 1)
                {
                    stringkey = "DamageMulti";
                }
                else
                {
                    stringkey = "DamageMono";
                }
                break;

            case HealEffect heal:
                stringkey = "HealOther";
                break;

            case ArmorEffect Armor:
                stringkey = "Buff";
                break;

            case ShieldEffect shield:
                stringkey = "Ward";
                break;

            case AlterPowerEffect alter:
                if (alter.alterAmount > 0)
                {
                    stringkey = "Buff";
                }
                else
                {
                    stringkey = "Debuff";
                }
                break;
            case AlterPowerGridEffect alter:
                if (alter.Amount > 0)
                {
                    stringkey = "Buff";
                }
                else
                {
                    stringkey = "Debuff";
                }
                break;
            case AlterCostEffect alter:
                if (alter.alterAmount > 0)
                {
                    stringkey = "Debuff";
                }
                else
                {
                    stringkey = "Buff";
                }
                break;
            case AlterStaminaEffect alter:
                if (alter.alterAmount > 0)
                {
                    stringkey = "Buff";
                }
                else
                {
                    stringkey = "Debuff";
                }
                break;
            case GainHPEffect alter:
                if (alter.GainAmount > 0)
                {
                    stringkey = "Buff";
                }
                else
                {
                    stringkey = "Debuff";
                }
                break;
            case DisableEffect disable:
                stringkey = "Debuff";
                break;
            case EnableEffect enable:
                stringkey = "Buff";
                break;
            case InvocEffect invoc:
                stringkey = "Invoc";
                break;
            case LifeLossEffect LifeLoss:
                stringkey = "LifeLoss";
                break;
            case SacEffect Sac:
                stringkey = "Debuff";
                break;
            case DiscardEffect discard:
                stringkey = "Discard";
                break;
        }

        if (stringkey == "")
        {
            // Suppress logo
            Transform parent = IntentLogoDisplay.transform;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Destroy(parent.GetChild(i).gameObject);
            }
        }
        else
        {
            IconCreator.Instance.CreateIcon(0,stringkey, IntentLogoDisplay.transform);
            UpdateIntentLogoColor(false);
        }
    }
    public int CalculateBonusPower()
    {
        int passiveBonus = combatSystem.GetPassive(BasicParam.Power, Enemy_Player_ENUM.Enemy, null, null, this);
        int finalDMG = BonusPower + passiveBonus;

        return finalDMG;
    }

    public int CalculateBonusLife()
    {
        int passiveBonus = combatSystem.GetPassive(BasicParam.Life,Enemy_Player_ENUM.Enemy,null,null,this);;
        int finalHP = BonusLife + passiveBonus;

        return finalHP;
    }

    public void UpdateMaxLife()
    {
        if (PermanentData == null) return;

        int oldMaxLife = MaxLife;
        MaxLife = Mathf.Max(0, PermanentData.Life + CalculateBonusLife());

        int delta = MaxLife - oldMaxLife;

        if (delta > 0)
        {
            currentLife += delta;
        }

        currentLife = Mathf.Clamp(currentLife, 0, MaxLife);

        if (currentLife <= 0 && !IsDead)
        {
            DieEnemySlotGA dieEnemySlotGA = new(this);
            ActionSystem.Instance.AddReaction(dieEnemySlotGA);
            IsDead = true;
        }

        if (MaxLife > oldMaxLife)
        {
            EventInfo eventInfo = new EventInfo(Events.WhenPermaGainParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            TriggerEventGA triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);
        }
        else if (oldMaxLife > MaxLife)
        {
            EventInfo eventInfo = new EventInfo(Events.WhenPermaLoseParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            TriggerEventGA triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);
        }

        UpdateLifeText();
    }

    public void ActivateAuraVisual()
    {
        if (AuraSpriteRenderer != null)
        {
            AuraSpriteRenderer.gameObject.SetActive(true);   
        }
    }

    public void deactivateAuraVisual()
    {
        if (AuraSpriteRenderer != null)
        {
            AuraSpriteRenderer.gameObject.SetActive(false);            
        }
    }

    public void TakeDamage(int Amount, Card CardActionner = null, GameObject Actionner = null)
    {
        if (Amount <= 0) return;

        PermanentView Pstriker = null;
        EnemySlotView Estriker = null;
        Card Cstriker = null;
        EventInfo eventInfo = new EventInfo();
        TriggerEventGA triggerEventGA;

        if (Actionner != null)
        {
            if (Actionner.GetComponent<PermanentView>() != null)
            {
                Pstriker = Actionner.GetComponent<PermanentView>();
            }
            else if (Actionner.GetComponent<EnemySlotView>() != null)
            {
                Estriker = Actionner.GetComponent<EnemySlotView>();
            }
        }
        else if (CardActionner != null)
        {
            Cstriker = CardActionner;
        }

        if (!IsDead)
        {
            transform.DOShakePosition(0.2f, 0.5f);
            eventInfo = new EventInfo(Events.OnSelfDamaged, Enemy_Player_ENUM.NULL, KeyWordType.NULL,BasicParam.NULL);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);
        }

        if (currentArmor > 0)
        {
            int DamageAmountToLife = 0;
            if (currentArmor >= Amount)
            {
                currentArmor -= Amount;
                RuntimeManager.PlayOneShot(BeingDamageOnArmorSound);
            }
            else
            {
                RuntimeManager.PlayOneShot(ArmorBreakSound);
                DamageAmountToLife = Amount - currentArmor;
                currentArmor = 0;
            }

            eventInfo = new EventInfo(Events.WhenPermaLoseParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Armor);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Armor);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            Amount = DamageAmountToLife;
        }

        if (Amount > 0)
        {
            eventInfo = new EventInfo(Events.WhenPermaLoseParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);
        }

        if (!IsDead && currentRiposte > 0 && this.KeyWords.Any(k => k.keyWordType == KeyWordType.Inert) == false)
        {
            if (Pstriker != null && Pstriker.KeyWords.Any(k => k.keyWordType == KeyWordType.Range) == false && currentPower > 0)
            {
                List<PermanentView> Pstrikers = new List<PermanentView>{Pstriker};
                DealDamageGA dealDamageGA = new DealDamageGA(true,currentPower,1,new DynamicAmountInfo(),Pstrikers,null);
                dealDamageGA.SourceEffect = new DealDamageEffect();
                dealDamageGA.SourceEffect.DynamicConditionInfos = new List<DynamicConditionInfo>();
                dealDamageGA.SourceEffect.Actionner = this.gameObject;
                dealDamageGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(dealDamageGA);   
                currentRiposte--;                 
            }
        }

        currentLife -= Amount;
        if (currentLife <= 0)
        {

            if (!IsDead)
            {
                RuntimeManager.PlayOneShot(BeingDamageSound);
                DieEnemySlotGA dieEnemySlotGA = new(this);
                ActionSystem.Instance.AddReaction(dieEnemySlotGA);
                if (Pstriker != null)
                {
                    if (Pstriker.KeyWords.Any(k => k.keyWordType == KeyWordType.Collateral) && KeyWords.Any(k => k.keyWordType == KeyWordType.Ward))
                    {
                        CollateralTrigger(-currentLife, Pstriker, Estriker, Cstriker);
                        currentLife = 0;
                    }
                    OnKillTrigger(Pstriker, Estriker, Cstriker);
                }
                else if (Estriker != null)
                {
                    if (Estriker.KeyWords.Any(k => k.keyWordType == KeyWordType.Collateral) && KeyWords.Any(k => k.keyWordType == KeyWordType.Ward))
                    {
                        CollateralTrigger(-currentLife, Pstriker, Estriker, Cstriker);
                        currentLife = 0;
                    }
                    OnKillTrigger(Pstriker, Estriker, Cstriker);
                }
                else if (Cstriker != null)
                {
                    if (Cstriker.KeyWords.Any(k => k.keyWordType == KeyWordType.Collateral) && KeyWords.Any(k => k.keyWordType == KeyWordType.Ward))
                    {
                        CollateralTrigger(-currentLife, Pstriker, Estriker, Cstriker);
                        currentLife = 0;
                    }
                        
                    OnKillTrigger(Pstriker, Estriker, Cstriker);
                }
                IsDead = true;
            }
        }
        else
        {
            RuntimeManager.PlayOneShot(BeingDamageSound);
        }

        UpdateLifeText();
        UpdateArmorText();
    }

    public void OnKillTrigger(PermanentView Pstriker, EnemySlotView Estriker, Card Cstriker)
    {
        EventInfo eventInfo = new EventInfo(Events.OnSelfKill, Enemy_Player_ENUM.NULL, KeyWordType.NULL,BasicParam.NULL);
        TriggerEventGA triggerEventGA = new(eventInfo, null, Cstriker, Pstriker, Estriker);
        ActionSystem.Instance.AddReaction(triggerEventGA);
    }

    public void CollateralTrigger(int CollateralAmount, PermanentView Pstriker, EnemySlotView Estriker, Card Cstriker)
    {
        if (CollateralAmount == 0) return;
        if (IsCore) return;
        if (Pstriker != null)
        {
            List<PermanentView> targets_Player = new List<PermanentView>{};
            foreach (PermanentView item in PlayerShielded)
            {
                targets_Player.Add(item);
            }
            List<EnemySlotView> targets_Enemy = new List<EnemySlotView>{};
            foreach (EnemySlotView item in EnemyShielded)
            {
                targets_Enemy.Add(item);
            }

            CounterTypeInfo counterTypeInfo = new();
            DynamicAmountInfo dynamicAmountInfo = new(DynamicAmount.NULL,Enemy_Player_ENUM.NULL,KeyWordType.NULL,counterTypeInfo,BasicParam.NULL,false,CardLocation.NULL);
            DealDamageGA dealDamageGA = new(false, CollateralAmount, 1, dynamicAmountInfo, targets_Player, targets_Enemy);
            dealDamageGA.Actionner = Pstriker.gameObject;
            dealDamageGA.SourceEffect = new DealDamageEffect();
            dealDamageGA.powerBased = false;
            dealDamageGA.ActivateToolTip = false;
            dealDamageGA.SFX = !AudioManager.Instance.IsValid(CollateralSound) ? AudioManager.Instance.CollateralSound : CollateralSound;
            ActionSystem.Instance.AddReaction(dealDamageGA);
        }
        else if (Estriker != null)
        {
            List<PermanentView> targets_Player = new List<PermanentView>{};
            foreach (PermanentView item in PlayerShielded)
            {
                targets_Player.Add(item);
            }
            List<EnemySlotView> targets_Enemy = new List<EnemySlotView>{};
            foreach (EnemySlotView item in EnemyShielded)
            {
                targets_Enemy.Add(item);
            }

            CounterTypeInfo counterTypeInfo = new();
            DynamicAmountInfo dynamicAmountInfo = new(DynamicAmount.NULL,Enemy_Player_ENUM.NULL,KeyWordType.NULL,counterTypeInfo,BasicParam.NULL,false,CardLocation.NULL);
            DealDamageGA dealDamageGA = new(false, CollateralAmount, 1, dynamicAmountInfo, targets_Player, targets_Enemy);
            dealDamageGA.Actionner = Estriker.gameObject;
            dealDamageGA.SourceEffect = new DealDamageEffect();
            dealDamageGA.powerBased = false;
            dealDamageGA.ActivateToolTip = false;
            dealDamageGA.SFX = !AudioManager.Instance.IsValid(CollateralSound) ? AudioManager.Instance.CollateralSound : CollateralSound;
            ActionSystem.Instance.AddReaction(dealDamageGA);
        }
        else if (Cstriker != null)
        {
            List<PermanentView> targets_Player = new List<PermanentView>{};
            foreach (PermanentView item in PlayerShielded)
            {
                targets_Player.Add(item);
            }
            List<EnemySlotView> targets_Enemy = new List<EnemySlotView>{};
            foreach (EnemySlotView item in EnemyShielded)
            {
                targets_Enemy.Add(item);
            }

            CounterTypeInfo counterTypeInfo = new();
            DynamicAmountInfo dynamicAmountInfo = new(DynamicAmount.NULL,Enemy_Player_ENUM.NULL,KeyWordType.NULL,counterTypeInfo,BasicParam.NULL,false,CardLocation.NULL);
            DealDamageGA dealDamageGA = new(false, CollateralAmount, 1, dynamicAmountInfo, targets_Player, targets_Enemy);
            dealDamageGA.CardActionner = Cstriker;
            dealDamageGA.SourceEffect = new DealDamageEffect();
            dealDamageGA.powerBased = false;
            dealDamageGA.ActivateToolTip = false;
            dealDamageGA.SFX = !AudioManager.Instance.IsValid(CollateralSound) ? AudioManager.Instance.CollateralSound : CollateralSound;
            ActionSystem.Instance.AddReaction(dealDamageGA);
        }
    }

    public void TakeHeal(int Amount)
    {
        currentLife += Amount;
        if (currentLife > MaxLife)
        {
            currentLife = MaxLife;
        }

        EventInfo eventInfo = new EventInfo(Events.WhenPermaGainParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
        TriggerEventGA triggerEventGA = new(eventInfo, null, null, null, this);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
        triggerEventGA = new(eventInfo, null, null, null, this);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        RuntimeManager.PlayOneShot(BeingHealSound);
        transform.DOShakePosition(0f, 0.1f);
        UpdateLifeText();
    }

    public void TakeArmor(int Amount)
    {
        currentArmor += Amount;
        if (currentArmor < 0)
        {
            currentArmor = 0;
        }

        EventInfo eventInfo = new EventInfo(Events.WhenPermaGainParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Armor);
        TriggerEventGA triggerEventGA = new(eventInfo, null, null, null, this);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Armor);
        triggerEventGA = new(eventInfo, null, null, null, this);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        RuntimeManager.PlayOneShot(BeingArmorSound);
        transform.DOShakePosition(0f, 0.1f);
        UpdateArmorText();
    }

    public void TakeShield(PermanentView playerShielder = null, EnemySlotView enemyShielder = null)
    {
        if (!UnShieldable)
        {
            if (playerShielder != null)
            {
                RuntimeManager.PlayOneShot(BeingShieldSound);
                if (!PlayerShielder.Contains(playerShielder))
                {
                    PlayerShielder.Add(playerShielder);
                    playerShielder.GetComponent<PermanentView>().EnemyShielded.Add(this);
                }
            }

            if (enemyShielder != null)
            {
                RuntimeManager.PlayOneShot(BeingShieldSound);
                if (!EnemyShielder.Contains(enemyShielder))
                {
                    EnemyShielder.Add(enemyShielder);
                    enemyShielder.GetComponent<EnemySlotView>().EnemyShielded.Add(this);
                }
            }
            if ((playerShielder != null) || (enemyShielder != null))
            {
                UpdateShield();
            }
        }
    }

    public void RemoveShield(PermanentView playerShielder = null, EnemySlotView enemyShielder = null)
    {
        if (playerShielder != null)
        {
            PlayerShielder.Remove(playerShielder);
        }
        if (enemyShielder != null)
        {
            EnemyShielder.Remove(enemyShielder);
        }
        if ((playerShielder != null) || (enemyShielder != null))
        {
            UpdateShield();
        }       
    }

    public void UnShield(PermanentView playerShielder = null, EnemySlotView enemyShielder = null)
    {
        if (playerShielder != null)
        {
            playerShielder.GetComponent<PermanentView>().EnemyShielded.Remove(this);
            PlayerShielder.Remove(playerShielder);
        }
        if (enemyShielder != null)
        {
            enemyShielder.GetComponent<EnemySlotView>().EnemyShielded.Remove(this);
            EnemyShielder.Remove(enemyShielder);
        }
        if ((playerShielder != null) || (enemyShielder != null))
        {
            UpdateShield();
        }
    }

    public void UpdateShield()
    {
        if (ShieldVisual != null)
        {
            if (PlayerShielder.Count != 0 || EnemyShielder.Count != 0)
            {
                ShieldVisual.SetActive(true);
                Shielded = true;
            }
            else
            {
                RuntimeManager.PlayOneShot(LoseShieldSound);
                ShieldVisual.SetActive(false);
                Shielded = false;
            }            
        }
    }

    public void TakeAlterPower(AlterPowerGA Ga)
    {
        if (IsDead) return;

        if (Ga.Amount > 0)
        {
            RuntimeManager.PlayOneShot(GainPowerSound);
        }
        else if (Ga.Amount < 0)
        {
            RuntimeManager.PlayOneShot(LosePowerSound);
        }
        else { return; }

        if (Ga.aditive)
        {
            // Cas additif : on ajoute toujours
            AffectedGA.Add(Ga);
        }
        else
        {
            // Cas normal : ajouter ou remplacer selon l'ID
            int index = AffectedGA.FindIndex(x => x.SourceEffect.EffectID == Ga.SourceEffect.EffectID);
            if (index == -1)
            {
                AffectedGA.Add(Ga);
            }
            else
            {
                AffectedGA[index] = Ga;
            }
        }

        if (transform != null)
        {
            transform.DOShakePosition(0f, 0.1f);
        }

        UpdateBonusPowerAmount();
        UpdatePower();
    }

    public void TakeAlterLife(GainLifeGA Ga)
    {
        if (IsDead) return;

        if (Ga.Amount > 0)
        {
            RuntimeManager.PlayOneShot(BuffLifeSound);
        }
        else if (Ga.Amount < 0)
        {
            RuntimeManager.PlayOneShot(DebuffLifeSound);
        }
        else { return; }

        if (Ga.aditive)
        {
            // Cas additif : on ajoute toujours
            AffectedGA.Add(Ga);
        }
        else
        {
            // Cas normal : ajouter ou remplacer selon l'ID
            int index = AffectedGA.FindIndex(x => x.SourceEffect.EffectID == Ga.SourceEffect.EffectID);
            if (index == -1)
            {
                AffectedGA.Add(Ga);
            }
            else
            {
                AffectedGA[index] = Ga;
            }
        }

        UpdateBonusLifeAmount();
        UpdateMaxLife();
    }
    
    public void UpdateBonusPowerAmount()
    {
        BonusPower = 0;
        foreach (GameAction Ga in AffectedGA)
        {
            if (Ga is AlterPowerGA)
            {
                AlterPowerGA alterPowerGa = (AlterPowerGA) Ga;
                BonusPower += alterPowerGa.Amount;
            }
        }
    }

    public void TakeLifeLoss(int Amount)
    {
        if (IsDead) return;
        if (Amount <= 0) return;

        transform.DOShakePosition(0.2f, 0.5f);
        EventInfo eventInfo = new EventInfo(Events.OnSelfDamaged, Enemy_Player_ENUM.NULL, KeyWordType.NULL,BasicParam.NULL);
        TriggerEventGA triggerEventGA = new(eventInfo, null, null, null, this);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        if (Amount > 0)
        {
            eventInfo = new EventInfo(Events.WhenPermaGainParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);
        }
        else
        {
            eventInfo = new EventInfo(Events.WhenPermaLoseParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenPermaChangeParam, Enemy_Player_ENUM.Enemy, KeyWordType.NULL, BasicParam.Life);
            triggerEventGA = new(eventInfo, null, null, null, this);
            ActionSystem.Instance.AddReaction(triggerEventGA);            
        }

        currentLife -= Amount;
        if (currentLife <= 0 && !IsDead)
        {
            DieEnemySlotGA dieEnemySlotGA = new(this);
            ActionSystem.Instance.AddReaction(dieEnemySlotGA);
            IsDead = true;
        }
        else
        {
            RuntimeManager.PlayOneShot(TakeLifeLossSound);
        }

        UpdateLifeText();
    }
    
    public void UpdateBonusLifeAmount()
    {
        BonusLife = 0;
        foreach (GameAction Ga in AffectedGA)
        {
            if (Ga is GainLifeGA)
            {
                GainLifeGA alterLifeGa = (GainLifeGA)Ga;
                BonusLife += alterLifeGa.Amount;
            }
        }
    }

    public void Refresh()
    {
        foreach (Effect effect in GameEventSystem.Instance.RetrieveEffectsFor(null,null,this))
        {
            foreach (EventInfo item in effect.EventInfos)
            {
                if (item.Events == Events.OnSelect)
                {
                    effect.ActivateLeft = effect.ActivateNumber;
                }
            }
        }
    }

    public void ActiveSelectEffect()
    {
        UniVisualEffect.SetSelected(1f);
        RuntimeManager.PlayOneShot(SelectedSound);
    }

    public void RemoveSelectEffect(bool SoundUp = true)
    {
        UniVisualEffect.SetSelected(0f);
        if (SoundUp)
        {
            RuntimeManager.PlayOneShot(UnSelectedSound);
        }
    }
}
