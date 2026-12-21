using SerializeReferenceEditor;
using UnityEngine;
using System;
using System.Collections.Generic;
using FMODUnity;

[System.Serializable]
public abstract class Effect
{
    [Header("Mandatory")]
    [SerializeField] public bool ActivateToolTip = true;
    [SerializeField] public int Priority = 0;
    [SerializeField] public ActionnerType actionnerType;
    [SerializeField] public List<EventInfo> EventInfos;
    [SerializeField] public CounterTypeInfo TypeOfCounter;
    [SerializeField] public int CounterValue;
    [SerializeField] public bool ModuloValue;
    [SerializeField] public bool HollowEffect;
    [SerializeField] public bool PayXEffect;
    [SerializeField] public int MultiHit;
    [SerializeField] public EventReference SFX;

    [Header("For Select Event")]
    [SerializeField] public int ActivateNumber = 1;
    [SerializeField] public bool ORChoice = false;

    [Header("Enemy_Only")]
    [SerializeField] public String Intent_Title;
    [SerializeField] public string number;
    [SerializeField] public bool DynamicTargeting;
    [SerializeField] public List<PriorityInfo> PriorityList = new List<PriorityInfo>();

    [Header("On Delayed Events")]

    [SerializeField] public int Duration;
    [SerializeField] public EventInfo DurationType;
    [SerializeField] public bool TriggerOnDurationEnd;
    [SerializeField] public bool CancelOnDeath = true;

    [Header("On Condition Effect")]
    [field: SerializeReference, SR] public List<DynamicConditionInfo> DynamicConditionInfos;

    [Header("Linked Effect")]
    [field: SerializeReference, SR] public Effect LinkedEffect;

    [HideInInspector] public virtual string EffectDescription => "";
    [HideInInspector] public virtual List<TargetLimitationInfo> EffectTargetLimitations => null;
    [HideInInspector] public virtual TargetModeInfo EffectTargetModeInfo => null;
    [HideInInspector] public virtual int EffectTargetNumber => 0;
    [HideInInspector] public virtual bool EffectTargetUpTo => true;
    [HideInInspector] public virtual bool CanBeDisableEffect => false;
    [HideInInspector] public GameObject Actionner;
    [HideInInspector] public Card CardActionner;
    [HideInInspector] public List<PermanentView> TargetForLinked_Player;
    [HideInInspector] public List<EnemySlotView> TargetForLinked_Enemy;
    [HideInInspector] public List<Card> TargetForLinked_Card;
    [HideInInspector] public Effect ParentEffect;
    [HideInInspector] public int PayXValue;
    [HideInInspector] public int ActivateLeft;

    [HideInInspector] public List<PermanentView> PreTargetPermanentView;
    [HideInInspector] public List<EnemySlotView> PreTargetEnemySlotView;

    [HideInInspector] public bool BypassEntryCondition = false;
    [HideInInspector] public bool Disabled = false;
    [HideInInspector] public string EffectID;

    [HideInInspector] public virtual bool IsPassive => false;

    protected Effect()
    {
    }

    public void CopyEnemyDataTo(Effect clone)
    {
        if (clone == null) return;

        clone.PriorityList = PriorityList != null
            ? new List<PriorityInfo>(PriorityList)
            : new List<PriorityInfo>();

        if (this is EffectGroup source && clone is EffectGroup target
            && source.EffectGroups != null && target.EffectGroups != null)
        {
            int count = Mathf.Min(source.EffectGroups.Count, target.EffectGroups.Count);
            for (int i = 0; i < count; i++)
            {
                if (source.EffectGroups[i] != null)
                    source.EffectGroups[i].CopyEnemyDataTo(target.EffectGroups[i]);
            }
        }
    }

    public bool HasActivationLeft()
    {
        if (ActivateLeft > 0 && EventInfos != null)
        {
            foreach (EventInfo eventInfo in EventInfos)
            {
                if (eventInfo.Events == Events.OnSelect)
                    return true;
            }
        }

        if (this is EffectGroup group && group.EffectGroups != null)
        {
            foreach (Effect child in group.EffectGroups)
            {
                if (child != null && child.HasActivationLeft())
                    return true;
            }
        }

        if (this is ChoiceEffect choice && choice.EffectsForPlayerChoice != null)
        {
            foreach (Effect child in choice.EffectsForPlayerChoice)
            {
                if (child != null && child.HasActivationLeft())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsDeathTrigger()
    {
        foreach (EventInfo eventInfo in EventInfos)
        {
            if (eventInfo.Events == Events.OnSelfDeath)
            {
                return true;
            }
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDeathTrigger())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDeathTrigger())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsSacTrigger()
    {
        foreach (EventInfo eventInfo in EventInfos)
        {
            if (eventInfo.Events == Events.OnSelfSacrifice)
            {
                return true;
            }
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsSacTrigger())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsSacTrigger())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsOnSelfDamagedTrigger()
    {
        foreach (EventInfo eventInfo in EventInfos)
        {
            if (eventInfo.Events == Events.OnSelfDamaged)
            {
                return true;
            }
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsSacTrigger())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsSacTrigger())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsDiscardEffect()
    {
        if (this is DiscardEffect)
        {
            return true;
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDiscardEffect())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDiscardEffect())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsDynamicTargeting()
    {
        if (this is DealDamageEffect dealDamageEffect)
        {
            if (dealDamageEffect.DynamicTargeting)
                return true;
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsHealSelf()
    {
        if (this is HealEffect healEffect)
        {
            if (healEffect.targetModeInfo.targetMode == TargetMode.Self)
                return true;                
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsThornsEffect()
    {
        if (this is DealDamageEffect dealDamageEffect)
        {
            if (dealDamageEffect.targetModeInfo.targetMode == TargetMode.Core)
            {
                foreach (EventInfo eventInfo in EventInfos)
                {
                    if (eventInfo.Events == Events.OnSelfDamaged)
                        return true; 
                }
            }              
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsPingEffect()
    {
        if (this is DealDamageEffect)
        {
            foreach (EventInfo eventInfo in EventInfos)
            {
                if (eventInfo.Events != Events.OnSelfDamaged && 
                (
                    eventInfo.Events == Events.WhenCardExitExhaust ||
                    eventInfo.Events == Events.WhenDiscard ||
                    eventInfo.Events == Events.WhenDraw ||
                    eventInfo.Events == Events.WhenExaust ||
                    eventInfo.Events == Events.WhenGlobalCounter ||
                    eventInfo.Events == Events.WhenInternCounter ||
                    eventInfo.Events == Events.WhenPermaChangeParam ||
                    eventInfo.Events == Events.WhenPermaDie ||
                    eventInfo.Events == Events.WhenPermaETB ||
                    eventInfo.Events == Events.WhenPermaExaust ||
                    eventInfo.Events == Events.WhenPermaGainParam ||
                    eventInfo.Events == Events.WhenPermaGainType ||
                    eventInfo.Events == Events.WhenPermaLoseParam ||
                    eventInfo.Events == Events.WhenPermaLoseType ||
                    eventInfo.Events == Events.WhenPermaSac ||
                    eventInfo.Events == Events.WhenPlayType ||
                    eventInfo.Events == Events.WhenShuffle
                ))
                    return true; 
            }        
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsTaxEffect()
    {
        if (this is AlterCostEffect alterCostEffect)
        {
            if (alterCostEffect.alterAmount > 0)
            {
                return true;
            } 
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsScalingEffect()
    {
        if (this is AlterPowerEffect alterPowerEffect)
        {
            if (alterPowerEffect.alterAmount > 0)
            {
                foreach (EventInfo eventInfo in EventInfos)
                {
                    if (
                        eventInfo.Events == Events.WhenCardExitExhaust ||
                        eventInfo.Events == Events.WhenDiscard ||
                        eventInfo.Events == Events.WhenDraw ||
                        eventInfo.Events == Events.WhenExaust ||
                        eventInfo.Events == Events.WhenGlobalCounter ||
                        eventInfo.Events == Events.WhenInternCounter ||
                        eventInfo.Events == Events.WhenPermaChangeParam ||
                        eventInfo.Events == Events.WhenPermaDie ||
                        eventInfo.Events == Events.WhenPermaETB ||
                        eventInfo.Events == Events.WhenPermaExaust ||
                        eventInfo.Events == Events.WhenPermaGainParam ||
                        eventInfo.Events == Events.WhenPermaGainType ||
                        eventInfo.Events == Events.WhenPermaLoseParam ||
                        eventInfo.Events == Events.WhenPermaLoseType ||
                        eventInfo.Events == Events.WhenPermaSac ||
                        eventInfo.Events == Events.WhenPlayType ||
                        eventInfo.Events == Events.WhenShuffle
                    )
                        return true; 
                } 
            } 
        }
        if (this is GainHPEffect gainHPEffect)
        {
            if (gainHPEffect.GainAmount > 0)
            {
                foreach (EventInfo eventInfo in EventInfos)
                {
                    if (
                        eventInfo.Events == Events.WhenCardExitExhaust ||
                        eventInfo.Events == Events.WhenDiscard ||
                        eventInfo.Events == Events.WhenDraw ||
                        eventInfo.Events == Events.WhenExaust ||
                        eventInfo.Events == Events.WhenGlobalCounter ||
                        eventInfo.Events == Events.WhenInternCounter ||
                        eventInfo.Events == Events.WhenPermaChangeParam ||
                        eventInfo.Events == Events.WhenPermaDie ||
                        eventInfo.Events == Events.WhenPermaETB ||
                        eventInfo.Events == Events.WhenPermaExaust ||
                        eventInfo.Events == Events.WhenPermaGainParam ||
                        eventInfo.Events == Events.WhenPermaGainType ||
                        eventInfo.Events == Events.WhenPermaLoseParam ||
                        eventInfo.Events == Events.WhenPermaLoseType ||
                        eventInfo.Events == Events.WhenPermaSac ||
                        eventInfo.Events == Events.WhenPlayType ||
                        eventInfo.Events == Events.WhenShuffle
                    )
                        return true; 
                } 
            }             
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDynamicTargeting())
                    return true;
            }
        }

        return false;
    }

    public bool ContainsOnSelfDrawTrigger()
    {
        foreach (EventInfo eventInfo in EventInfos)
        {
            if (eventInfo.Events == Events.OnSelfDraw)
            {
                return true;
            }
        }

        if (this is EffectGroup effectGroup)
        {
            foreach (Effect childEffect in effectGroup.EffectGroups)
            {
                if (childEffect.ContainsDeathTrigger())
                    return true;
            }
        }

        if (this is ChoiceEffect choiceEffect)
        {
            foreach (Effect childEffect in choiceEffect.EffectsForPlayerChoice)
            {
                if (childEffect.ContainsDeathTrigger())
                    return true;
            }
        }

        return false;
    }

    public abstract GameAction GetGameAction();
    public abstract GameAction GetCounterMesure();
    public virtual Effect Clone()
    {
        return null;
    }
}
