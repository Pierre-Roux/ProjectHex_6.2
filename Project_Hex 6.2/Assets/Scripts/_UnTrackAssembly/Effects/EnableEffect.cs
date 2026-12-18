using System;
using System.Collections.Generic;
using FMODUnity;
using SerializeReferenceEditor;
using UnityEngine;

public class EnableEffect : Effect
{
    [Header("Effect Param")]
    [SerializeField] public TargetModeInfo targetModeInfo;
    [SerializeField] public override TargetModeInfo EffectTargetModeInfo => targetModeInfo;

    [Header("For Manual Target only")]

    [SerializeField] private bool TargetUpTo = true;
    public override bool EffectTargetUpTo => TargetUpTo;

    [SerializeField] private int targetNumber = 1;
    public override int EffectTargetNumber => targetNumber;

    [field: SerializeReference, SR] private List<TargetLimitationInfo> targetLimitations;
    public override List<TargetLimitationInfo> EffectTargetLimitations => targetLimitations;

    public EnableEffect() { }

    public EnableEffect(string effectID, bool activateToolTip, int priority, bool dynamicTargeting, List<PermanentView> preTargetPermanentView, List<EnemySlotView> preTargetEnemySlotView, bool hollowEffect, bool payXEffect, int payXValue, int multiHit, int activateNumber, int activateLeft, bool orChoice,List<DynamicConditionInfo> dynamicConditionInfos, TargetModeInfo TargetModeInfo, List<TargetLimitationInfo> TargetLimitations, int TargetNumber, bool targetUpTo, ActionnerType ActionnerType, List<EventInfo> Event, bool cancelOnDeath, GameObject actionner, Card cardActionner, String intent_Title, String Number, int duration, EventInfo durationType, bool triggerOnDurationEnd, Effect linkedEffect, List<PermanentView> targetForLinked_Player, List<EnemySlotView> targetForLinked_Enemy, EventReference sfx,CounterTypeInfo typeOfCounter, int counterValue, bool moduloValue)
    {
        Priority = priority;
        DynamicTargeting = dynamicTargeting;
        PreTargetPermanentView = preTargetPermanentView;
        PreTargetEnemySlotView = preTargetEnemySlotView;
        HollowEffect = hollowEffect;
        ActivateToolTip = activateToolTip;
        EffectID = effectID;
        PayXEffect = payXEffect;
        PayXValue = payXValue;
        MultiHit = multiHit;
        ActivateNumber = activateNumber;
        ActivateLeft = activateLeft;
        ORChoice = orChoice;
        targetModeInfo = TargetModeInfo;
        DynamicConditionInfos = dynamicConditionInfos;
        targetNumber = TargetNumber;
        TargetUpTo = targetUpTo;
        targetLimitations = TargetLimitations;
        actionnerType = ActionnerType;
        CardActionner = cardActionner;
        EventInfos = Event;
        CancelOnDeath = cancelOnDeath;
        Actionner = actionner;
        Intent_Title = intent_Title;
        number = Number;
        Duration = duration;
        DurationType = durationType;
        TriggerOnDurationEnd = triggerOnDurationEnd;
        LinkedEffect = linkedEffect;
        TargetForLinked_Player = targetForLinked_Player;
        TargetForLinked_Enemy = targetForLinked_Enemy;
        SFX = sfx;
        TypeOfCounter = typeOfCounter;
        CounterValue = counterValue;
        ModuloValue = moduloValue;
    }

    public override GameAction GetGameAction()
    {
        if (!BypassEntryCondition)
        {
            if (DynamicConditionInfos.Count != 0)
            {
                if (Actionner == null)
                {
                    if (!ConditionSystem.Instance.TestCondition(DynamicConditionInfos, CardActionner, null, null))
                    {
                        return null;
                    }
                }
                else
                {
                    if (!ConditionSystem.Instance.TestCondition(DynamicConditionInfos, CardActionner, Actionner.GetComponent<PermanentView>(), Actionner.GetComponent<EnemySlotView>()))
                    {
                        return null;
                    }
                }
            }
        }

        if (actionnerType == ActionnerType.NONE)
        {
            if (targetModeInfo.targetMode == TargetMode.Manual)
            {
                EnableGA enableGA = new(null, null);
                enableGA.CardActionner = CardActionner;
                enableGA.Actionner = Actionner;
                enableGA.SourceEffect = this;
                enableGA.ActivateToolTip = false;
                enableGA.SFX = !AudioManager.Instance.IsValid(SFX) ? AudioManager.Instance.Effect_EnableSound : SFX;
                StartManualTargetingGA startManualTargetingGA = new(enableGA, targetNumber, TargetUpTo, this, targetLimitations);
                startManualTargetingGA.SourceEffect = this;
                startManualTargetingGA.ActivateToolTip = ActivateToolTip;
                return startManualTargetingGA;
            }
            else if (DynamicTargeting)
            {
                EnableGA enableGA = new(PreTargetPermanentView, PreTargetEnemySlotView);
                enableGA.CardActionner = CardActionner;
                enableGA.Actionner = Actionner;
                enableGA.SourceEffect = this;
                enableGA.ActivateToolTip = ActivateToolTip;
                enableGA.SFX = !AudioManager.Instance.IsValid(SFX) ? AudioManager.Instance.Effect_EnableSound : SFX;
                return enableGA;
            }
            else if (targetModeInfo.targetMode == TargetMode.EffectParent_Targets)
            {
                EnableGA enableGA = new(ParentEffect.TargetForLinked_Player, ParentEffect.TargetForLinked_Enemy);
                enableGA.CardActionner = CardActionner;
                enableGA.Actionner = Actionner;
                enableGA.SourceEffect = this;
                enableGA.ActivateToolTip = ActivateToolTip;
                enableGA.SFX = !AudioManager.Instance.IsValid(SFX) ? AudioManager.Instance.Effect_EnableSound : SFX;
                return enableGA;
            }
            else
            {
                var (playerTargets, enemyTargets) = TargetSystem.GetTargets(targetModeInfo, null, this);
                TargetForLinked_Player = playerTargets;
                TargetForLinked_Enemy = enemyTargets;

                EnableGA enableGA = new(playerTargets, enemyTargets);
                enableGA.CardActionner = CardActionner;
                enableGA.Actionner = Actionner;
                enableGA.SourceEffect = this;
                enableGA.ActivateToolTip = ActivateToolTip;
                enableGA.SFX = !AudioManager.Instance.IsValid(SFX) ? AudioManager.Instance.Effect_EnableSound : SFX;
                return enableGA;
            }
        }
        else
        {
            if (actionnerType == ActionnerType.ENEMY)
            {
                if (targetModeInfo.targetMode == TargetMode.Manual)
                {
                    EnemyEnableGA enemyEnableGA = new(null, null);
                    enemyEnableGA.Actionner = Actionner;
                    enemyEnableGA.SourceEffect = this;
                    enemyEnableGA.ActivateToolTip = false;
                    enemyEnableGA.SFX = !AudioManager.Instance.IsValid(SFX) ? AudioManager.Instance.Effect_EnableSound : SFX;
                    StartManualTargetingGA startManualTargetingGA = new(enemyEnableGA, targetNumber, TargetUpTo, this, targetLimitations);
                    startManualTargetingGA.SourceEffect = this;
                    startManualTargetingGA.ActivateToolTip = ActivateToolTip;
                    return startManualTargetingGA;
                }
                else
                {
                    List<PermanentView> playerTargets;
                    List<EnemySlotView> enemyTargets;

                    if (DynamicTargeting)
                    {
                        playerTargets = PreTargetPermanentView;
                        enemyTargets = PreTargetEnemySlotView;
                    }
                    else if (targetModeInfo.targetMode == TargetMode.EffectParent_Targets)
                    {
                        playerTargets = ParentEffect.TargetForLinked_Player;
                        enemyTargets = ParentEffect.TargetForLinked_Enemy;
                    }
                    else
                    {
                        (playerTargets, enemyTargets) = TargetSystem.GetTargets(targetModeInfo, Actionner, this);

                        TargetForLinked_Player = playerTargets;
                        TargetForLinked_Enemy = enemyTargets;
                    }

                    EnemyEnableGA enemyEnableGA = new(playerTargets, enemyTargets);
                    enemyEnableGA.Actionner = Actionner;
                    enemyEnableGA.SourceEffect = this;
                    enemyEnableGA.ActivateToolTip = ActivateToolTip;
                    enemyEnableGA.SFX = !AudioManager.Instance.IsValid(SFX) ? AudioManager.Instance.Effect_EnableSound : SFX;
                    return enemyEnableGA;
                }
            }
            else if (actionnerType == ActionnerType.PLAYER)
            {
                if (targetModeInfo.targetMode == TargetMode.Manual)
                {
                    PlayerEnableGA playerEnableGA = new(null, null);
                    playerEnableGA.Actionner = Actionner;
                    playerEnableGA.SourceEffect = this;
                    playerEnableGA.ActivateToolTip = false;
                    playerEnableGA.SFX = !AudioManager.Instance.IsValid(SFX) ? AudioManager.Instance.Effect_EnableSound : SFX;
                    StartManualTargetingGA startManualTargetingGA = new(playerEnableGA, targetNumber, TargetUpTo, this, targetLimitations);
                    startManualTargetingGA.SourceEffect = this;
                    startManualTargetingGA.ActivateToolTip = ActivateToolTip;
                    return startManualTargetingGA;
                }
                else
                {
                    List<PermanentView> playerTargets;
                    List<EnemySlotView> enemyTargets;

                    if (DynamicTargeting)
                    {
                        playerTargets = PreTargetPermanentView;
                        enemyTargets = PreTargetEnemySlotView;
                    }
                    else if (targetModeInfo.targetMode == TargetMode.EffectParent_Targets)
                    {
                        playerTargets = ParentEffect.TargetForLinked_Player;
                        enemyTargets = ParentEffect.TargetForLinked_Enemy;
                    }
                    else
                    {
                        (playerTargets, enemyTargets) = TargetSystem.GetTargets(targetModeInfo, Actionner, this);

                        TargetForLinked_Player = playerTargets;
                        TargetForLinked_Enemy = enemyTargets;
                    }

                    PlayerEnableGA playerEnableGA = new(playerTargets, enemyTargets);
                    playerEnableGA.Actionner = Actionner;
                    playerEnableGA.SourceEffect = this;
                    playerEnableGA.ActivateToolTip = ActivateToolTip;
                    playerEnableGA.SFX = !AudioManager.Instance.IsValid(SFX) ? AudioManager.Instance.Effect_EnableSound : SFX;
                    return playerEnableGA;
                }
            }
            else
            {
                Debug.LogError("Effect.GetGameAction returned Null");
                return null;
            }
        }
    }
    
    public override GameAction GetCounterMesure()
    {
        return null;
    }

    public override Effect Clone()
    {
        var clonedPlayerTargets = TargetForLinked_Player != null 
            ? new List<PermanentView>(TargetForLinked_Player) 
            : null;

        var clonedEnemyTargets = TargetForLinked_Enemy != null 
            ? new List<EnemySlotView>(TargetForLinked_Enemy) 
            : null;

        var clonedPrePlayerTargets = PreTargetPermanentView != null
            ? new List<PermanentView>(PreTargetPermanentView)
            : null;
            
        var clonedPreEnemyTargets = PreTargetEnemySlotView != null 
            ? new List<EnemySlotView>(PreTargetEnemySlotView) 
            : null;

        Effect clonedLinked = LinkedEffect != null ? LinkedEffect.Clone() : null;

        return new EnableEffect(
            EffectID,
            ActivateToolTip,
            Priority,
            DynamicTargeting,
            clonedPrePlayerTargets,
            clonedPreEnemyTargets,
            HollowEffect,
            PayXEffect,
            PayXValue,
            MultiHit,
            ActivateNumber,
            ActivateLeft,
            ORChoice,
            DynamicConditionInfos,
            targetModeInfo,
            targetLimitations,
            targetNumber,
            TargetUpTo,
            actionnerType,
            EventInfos,
            CancelOnDeath,
            Actionner,
            CardActionner,
            Intent_Title,
            number,
            Duration,
            DurationType,
            TriggerOnDurationEnd,
            clonedLinked,
            clonedPlayerTargets,
            clonedEnemyTargets,
            SFX,
            TypeOfCounter,
            CounterValue,
            ModuloValue
        );
    }
}
