using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;


public class PlayerSystem : Singleton<PlayerSystem>
{
    void OnEnable()
    {
        ActionSystem.AttachPerformer<AttackEnemyGA>(AttackEnemyPerformer); 
        ActionSystem.AttachPerformer<HealPlayerGA>(HealPlayerPerformer); 
        ActionSystem.AttachPerformer<ArmorPlayerGA>(ArmorPlayerPerformer); 
        ActionSystem.AttachPerformer<ShieldPlayerGA>(ShieldPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerUnShieldGA>(UnShieldPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerAlterPowerGA>(AlterPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerAlterStaminaGA>(AlterStamPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerAlterCardCostGA>(AlterCardCostPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerLifeLossGA>(LifeLossPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerGainLifeGA>(GainHPEnemyPerformer);
        ActionSystem.AttachPerformer<InvocPGA>(InvocPPerformer);
        ActionSystem.AttachPerformer<SacPGA>(SacPPerformer);
        ActionSystem.AttachPerformer<PlayerRefreshGA>(RefreshPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerExhaustGA>(ExhaustPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerRetrieveExhaustedGA>(PlayerRetrieveExhaustedPerformer);
        ActionSystem.AttachPerformer<PlayerAlterPowerGridGA>(AlterPowerGridPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerAddACopyGa>(PlayerAddACopyPlayerPerformer);
        ActionSystem.AttachPerformer<PlayerDisableGA>(DisablePlayerPerformer);
        ActionSystem.AttachPerformer<PlayerEnableGA>(EnablePlayerPerformer);

        ActionSystem.SubscribeReaction<AttackEnemyGA>(BeforeAttackPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<HealPlayerGA>(BeforeHealPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<ArmorPlayerGA>(BeforeArmorPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<ShieldPlayerGA>(BeforeShieldPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerUnShieldGA>(BeforeUnShieldPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerAlterPowerGA>(BeforeAlterPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerAlterStaminaGA>(BeforeAlterStamPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerAlterCardCostGA>(BeforeAlterCardCostPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerLifeLossGA>(BeforeLifeLossPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerGainLifeGA>(BeforeGainHPPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<InvocPGA>(BeforeInvocPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<SacPGA>(BeforeSacPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerRefreshGA>(BeforeRefreshPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerExhaustGA>(BeforeExhaustedPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerRetrieveExhaustedGA>(BeforeRetrieveExhaustedPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerAlterPowerGridGA>(BeforeAlterPowerGridPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerAddACopyGa>(BeforeAddACopyPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerDisableGA>(BeforeDisablePPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<PlayerEnableGA>(BeforeEnablePPerformerPreReaction, ReactionTiming.PRE);

    }

    void OnDisable()
    {
        ActionSystem.DetachPerformer<AttackEnemyGA>();
        ActionSystem.DetachPerformer<HealPlayerGA>();
        ActionSystem.DetachPerformer<ArmorPlayerGA>();
        ActionSystem.DetachPerformer<ShieldPlayerGA>();
        ActionSystem.DetachPerformer<PlayerUnShieldGA>();
        ActionSystem.DetachPerformer<PlayerAlterPowerGA>();
        ActionSystem.DetachPerformer<PlayerAlterStaminaGA>();
        ActionSystem.DetachPerformer<PlayerAlterCardCostGA>();
        ActionSystem.DetachPerformer<PlayerLifeLossGA>();
        ActionSystem.DetachPerformer<PlayerGainLifeGA>();
        ActionSystem.DetachPerformer<InvocPGA>();
        ActionSystem.DetachPerformer<SacPGA>();
        ActionSystem.DetachPerformer<PlayerRefreshGA>();
        ActionSystem.DetachPerformer<PlayerExhaustGA>();
        ActionSystem.DetachPerformer<PlayerRetrieveExhaustedGA>();
        ActionSystem.DetachPerformer<PlayerAlterPowerGridGA>();
        ActionSystem.DetachPerformer<PlayerAddACopyGa>();
        ActionSystem.DetachPerformer<PlayerDisableGA>();
        ActionSystem.DetachPerformer<PlayerEnableGA>();

        ActionSystem.UnsubscribeReaction<AttackEnemyGA>(BeforeAttackPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<HealPlayerGA>(BeforeHealPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<ArmorPlayerGA>(BeforeArmorPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<ShieldPlayerGA>(BeforeShieldPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerUnShieldGA>(BeforeUnShieldPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerAlterPowerGA>(BeforeAlterPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerAlterStaminaGA>(BeforeAlterStamPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerAlterCardCostGA>(BeforeAlterCardCostPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerLifeLossGA>(BeforeLifeLossPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerGainLifeGA>(BeforeGainHPPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<InvocPGA>(BeforeInvocPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<SacPGA>(BeforeSacPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerRefreshGA>(BeforeRefreshPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerExhaustGA>(BeforeExhaustedPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerRetrieveExhaustedGA>(BeforeRetrieveExhaustedPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerAlterPowerGridGA>(BeforeAlterPowerGridPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerAddACopyGa>(BeforeAddACopyPPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerDisableGA>(BeforeDisablePPerformerPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<PlayerEnableGA>(BeforeEnablePPerformerPreReaction, ReactionTiming.PRE);
    }

    private IEnumerator AttackEnemyPerformer(AttackEnemyGA attackEnemyGA)
    {
        if (attackEnemyGA.Actionner != null)
        {
            PermanentView Attacker = attackEnemyGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);
        }

        if (attackEnemyGA.playerTargets != null && attackEnemyGA.playerTargets.Count > 0)
        {
            DealDamageGA dealDamageGA = new(attackEnemyGA.powerBased, attackEnemyGA.Damage, attackEnemyGA.multiplyAmount, attackEnemyGA.DynamicAmountInfo, attackEnemyGA.playerTargets, null);
            dealDamageGA.Actionner = attackEnemyGA.Actionner;
            dealDamageGA.SourceEffect = attackEnemyGA.SourceEffect;
            dealDamageGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(dealDamageGA);
        }

        if (attackEnemyGA.enemyTargets != null && attackEnemyGA.enemyTargets.Count > 0)
        {
            DealDamageGA dealDamageGA = new(attackEnemyGA.powerBased, attackEnemyGA.Damage,attackEnemyGA.multiplyAmount, attackEnemyGA.DynamicAmountInfo, null, attackEnemyGA.enemyTargets);
            dealDamageGA.Actionner = attackEnemyGA.Actionner;
            dealDamageGA.SourceEffect = attackEnemyGA.SourceEffect;
            dealDamageGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(dealDamageGA);
        }
    }

    private IEnumerator HealPlayerPerformer(HealPlayerGA healPlayerGA)
    {
        if (healPlayerGA.Actionner != null)
        {
            PermanentView Attacker = healPlayerGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);
        }

        if (healPlayerGA.playerTargets != null && healPlayerGA.playerTargets.Count > 0)
        {
            HealGA healGA = new HealGA(healPlayerGA.HealAmount, healPlayerGA.multiplyAmount, healPlayerGA.DynamicAmountInfo, healPlayerGA.playerTargets, null);
            healGA.Actionner = healPlayerGA.Actionner;
            healGA.SourceEffect = healPlayerGA.SourceEffect;
            healGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(healGA);
        }

        if (healPlayerGA.enemyTargets != null && healPlayerGA.enemyTargets.Count > 0)
        {
            HealGA healGA = new HealGA(healPlayerGA.HealAmount, healPlayerGA.multiplyAmount, healPlayerGA.DynamicAmountInfo, null, healPlayerGA.enemyTargets);
            healGA.Actionner = healPlayerGA.Actionner;
            healGA.SourceEffect = healPlayerGA.SourceEffect;
            healGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(healGA);
        }
    }

    private IEnumerator ArmorPlayerPerformer(ArmorPlayerGA ArmorPlayerGA)
    {
        if (ArmorPlayerGA.Actionner != null)
        {
            PermanentView Attacker = ArmorPlayerGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);
        }

        if (ArmorPlayerGA.playerTargets != null && ArmorPlayerGA.playerTargets.Count > 0)
        {
            ArmorGA ArmorGA = new ArmorGA(ArmorPlayerGA.ArmorAmount, ArmorPlayerGA.multiplyAmount, ArmorPlayerGA.DynamicAmountInfo, ArmorPlayerGA.playerTargets, null);
            ArmorGA.Actionner = ArmorPlayerGA.Actionner;
            ArmorGA.SourceEffect = ArmorPlayerGA.SourceEffect;
            ArmorGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(ArmorGA);
        }

        if (ArmorPlayerGA.enemyTargets != null && ArmorPlayerGA.enemyTargets.Count > 0)
        {
            ArmorGA ArmorGA = new ArmorGA(ArmorPlayerGA.ArmorAmount, ArmorPlayerGA.multiplyAmount, ArmorPlayerGA.DynamicAmountInfo, null, ArmorPlayerGA.enemyTargets);
            ArmorGA.Actionner = ArmorPlayerGA.Actionner;
            ArmorGA.SourceEffect = ArmorPlayerGA.SourceEffect;
            ArmorGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(ArmorGA);
        }
    }

    private IEnumerator PlayerRetrieveExhaustedPerformer(PlayerRetrieveExhaustedGA playerRetrieveExhaustedGA)
    {
        if (playerRetrieveExhaustedGA.Actionner != null)
        {
            PermanentView Attacker = playerRetrieveExhaustedGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);
        }

        if (playerRetrieveExhaustedGA.cardTargets != null && playerRetrieveExhaustedGA.cardTargets.Count > 0)
        {
            RetrieveExhaustedGA retrieveExhaustedGA = new RetrieveExhaustedGA(playerRetrieveExhaustedGA.cardTargets, playerRetrieveExhaustedGA.InHand);
            retrieveExhaustedGA.SourceEffect = playerRetrieveExhaustedGA.SourceEffect;
            retrieveExhaustedGA.Actionner = playerRetrieveExhaustedGA.Actionner;
            retrieveExhaustedGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(retrieveExhaustedGA);
        }
    }
    
    private IEnumerator ExhaustPlayerPerformer(PlayerExhaustGA playerExhaustGA)
    {
        if (playerExhaustGA.Actionner != null)
        {
            PermanentView Attacker = playerExhaustGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (playerExhaustGA.playerTargets != null && playerExhaustGA.playerTargets.Count > 0)
            {
                ExhaustGA exhaustGA = new ExhaustGA(playerExhaustGA.playerTargets, null, null, playerExhaustGA.targetModeInfo);
                exhaustGA.SourceEffect = playerExhaustGA.SourceEffect;
                exhaustGA.Actionner = playerExhaustGA.Actionner;
                exhaustGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(exhaustGA);
            }

            if (playerExhaustGA.cardTargets != null && playerExhaustGA.cardTargets.Count > 0)
            {
                ExhaustGA exhaustGA = new ExhaustGA(null, null, playerExhaustGA.cardTargets, playerExhaustGA.targetModeInfo);
                exhaustGA.SourceEffect = playerExhaustGA.SourceEffect;
                exhaustGA.Actionner = playerExhaustGA.Actionner;
                exhaustGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(exhaustGA);
            }
        }
    }

    private IEnumerator ShieldPlayerPerformer(ShieldPlayerGA shieldPlayerGA)
    {
        if (shieldPlayerGA.Actionner != null)
        {
            PermanentView Attacker = shieldPlayerGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (shieldPlayerGA.playerTargets != null && shieldPlayerGA.playerTargets.Count > 0)
            {
                ShieldGA shieldGA = new ShieldGA(shieldPlayerGA.playerTargets, null);
                shieldGA.SourceEffect = shieldPlayerGA.SourceEffect;
                shieldGA.Actionner = shieldPlayerGA.Actionner;
                shieldGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(shieldGA);
            }

            if (shieldPlayerGA.enemyTargets != null && shieldPlayerGA.enemyTargets.Count > 0)
            {
                ShieldGA shieldGA = new ShieldGA(null, shieldPlayerGA.enemyTargets);
                shieldGA.SourceEffect = shieldPlayerGA.SourceEffect;
                shieldGA.Actionner = shieldPlayerGA.Actionner;
                shieldGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(shieldGA);
            }
        }
    }

    private IEnumerator UnShieldPlayerPerformer(PlayerUnShieldGA playerUnShieldGA)
    {
        if (playerUnShieldGA.Actionner != null)
        {
            PermanentView Attacker = playerUnShieldGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (playerUnShieldGA.playerTargets != null && playerUnShieldGA.playerTargets.Count > 0)
            {
                UnShieldGA shieldGA = new UnShieldGA(playerUnShieldGA.playerTargets, null);
                shieldGA.SourceEffect = playerUnShieldGA.SourceEffect;
                shieldGA.Actionner = playerUnShieldGA.Actionner;
                shieldGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(shieldGA);
            }

            if (playerUnShieldGA.enemyTargets != null && playerUnShieldGA.enemyTargets.Count > 0)
            {
                UnShieldGA shieldGA = new UnShieldGA(null, playerUnShieldGA.enemyTargets);
                shieldGA.SourceEffect = playerUnShieldGA.SourceEffect;
                shieldGA.Actionner = playerUnShieldGA.Actionner;
                shieldGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(shieldGA);
            }
        }
    }

    private IEnumerator RefreshPlayerPerformer(PlayerRefreshGA playerRefreshGA)
    {
        if (playerRefreshGA.Actionner != null)
        {
            PermanentView Attacker = playerRefreshGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (playerRefreshGA.playerTargets != null && playerRefreshGA.playerTargets.Count > 0)
            {
                RefreshGA refreshGA = new RefreshGA(playerRefreshGA.playerTargets, null);
                refreshGA.Actionner = playerRefreshGA.Actionner;
                refreshGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(refreshGA);
            }

            if (playerRefreshGA.enemyTargets != null && playerRefreshGA.enemyTargets.Count > 0)
            {
                RefreshGA refreshGA = new RefreshGA(null, playerRefreshGA.enemyTargets);
                refreshGA.Actionner = playerRefreshGA.Actionner;
                refreshGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(refreshGA);
            }
        }
    }

    private IEnumerator AlterPlayerPerformer(PlayerAlterPowerGA playerAlterPowerGA)
    {
        if (playerAlterPowerGA.Actionner != null)
        {
            PermanentView Attacker = playerAlterPowerGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);
            if (playerAlterPowerGA.passive)
            {
                AlterPowerGA alterPowerGA = new AlterPowerGA(playerAlterPowerGA.Amount, playerAlterPowerGA.multiplyAmount, playerAlterPowerGA.DynamicAmountInfo, playerAlterPowerGA.passive, playerAlterPowerGA.aditive, null, null, null, playerAlterPowerGA.targetModeInfo);
                alterPowerGA.SourceEffect = playerAlterPowerGA.SourceEffect;
                alterPowerGA.Actionner = playerAlterPowerGA.Actionner;
                alterPowerGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(alterPowerGA);
            }
            else
            {
                if (playerAlterPowerGA.playerTargets != null && playerAlterPowerGA.playerTargets.Count > 0)
                {
                    AlterPowerGA alterPowerGA = new AlterPowerGA(playerAlterPowerGA.Amount, playerAlterPowerGA.multiplyAmount, playerAlterPowerGA.DynamicAmountInfo, playerAlterPowerGA.passive, playerAlterPowerGA.aditive, playerAlterPowerGA.playerTargets, null, null);
                    alterPowerGA.SourceEffect = playerAlterPowerGA.SourceEffect;
                    alterPowerGA.Actionner = playerAlterPowerGA.Actionner;
                    alterPowerGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(alterPowerGA);
                }

                if (playerAlterPowerGA.enemyTargets != null && playerAlterPowerGA.enemyTargets.Count > 0)
                {
                    AlterPowerGA alterPowerGA = new AlterPowerGA(playerAlterPowerGA.Amount, playerAlterPowerGA.multiplyAmount, playerAlterPowerGA.DynamicAmountInfo, playerAlterPowerGA.passive, playerAlterPowerGA.aditive, null, playerAlterPowerGA.enemyTargets, null);
                    alterPowerGA.SourceEffect = playerAlterPowerGA.SourceEffect;
                    alterPowerGA.Actionner = playerAlterPowerGA.Actionner;
                    alterPowerGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(alterPowerGA);
                }  

                if (playerAlterPowerGA.cardTargets != null && playerAlterPowerGA.cardTargets.Count > 0)
                {
                    AlterPowerGA alterPowerGA = new AlterPowerGA(playerAlterPowerGA.Amount, playerAlterPowerGA.multiplyAmount, playerAlterPowerGA.DynamicAmountInfo, playerAlterPowerGA.passive, playerAlterPowerGA.aditive, null, playerAlterPowerGA.enemyTargets, null);
                    alterPowerGA.SourceEffect = playerAlterPowerGA.SourceEffect;
                    alterPowerGA.Actionner = playerAlterPowerGA.Actionner;
                    alterPowerGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(alterPowerGA);
                }  
            }
        }
    }

    private IEnumerator AlterStamPlayerPerformer(PlayerAlterStaminaGA playerAlterStaminaGA)
    {
        if (playerAlterStaminaGA.Actionner != null)
        {
            PermanentView Attacker = playerAlterStaminaGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (playerAlterStaminaGA.passive)
            {
                AlterStaminaGA alterStaminaGA = new AlterStaminaGA(playerAlterStaminaGA.Amount, playerAlterStaminaGA.multiplyAmount, playerAlterStaminaGA.DynamicAmountInfo, playerAlterStaminaGA.passive, playerAlterStaminaGA.aditive, null, null, null, playerAlterStaminaGA.targetModeInfo);
                alterStaminaGA.SourceEffect = playerAlterStaminaGA.SourceEffect;
                alterStaminaGA.Actionner = playerAlterStaminaGA.Actionner;
                alterStaminaGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(alterStaminaGA);
            }
            else
            {
                if (playerAlterStaminaGA.playerTargets != null && playerAlterStaminaGA.playerTargets.Count > 0)
                {
                    AlterStaminaGA alterStaminaGA = new AlterStaminaGA(playerAlterStaminaGA.Amount, playerAlterStaminaGA.multiplyAmount, playerAlterStaminaGA.DynamicAmountInfo, playerAlterStaminaGA.passive, playerAlterStaminaGA.aditive, playerAlterStaminaGA.playerTargets, null, null, playerAlterStaminaGA.targetModeInfo);
                    alterStaminaGA.SourceEffect = playerAlterStaminaGA.SourceEffect;
                    alterStaminaGA.Actionner = playerAlterStaminaGA.Actionner;
                    alterStaminaGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(alterStaminaGA);
                }

                if (playerAlterStaminaGA.enemyTargets != null && playerAlterStaminaGA.enemyTargets.Count > 0)
                {
                    AlterStaminaGA alterStaminaGA = new AlterStaminaGA(playerAlterStaminaGA.Amount, playerAlterStaminaGA.multiplyAmount, playerAlterStaminaGA.DynamicAmountInfo, playerAlterStaminaGA.passive, playerAlterStaminaGA.aditive, null, playerAlterStaminaGA.enemyTargets, null, playerAlterStaminaGA.targetModeInfo);
                    alterStaminaGA.SourceEffect = playerAlterStaminaGA.SourceEffect;
                    alterStaminaGA.Actionner = playerAlterStaminaGA.Actionner;
                    alterStaminaGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(alterStaminaGA);
                }

                if (playerAlterStaminaGA.cardTargets != null && playerAlterStaminaGA.cardTargets.Count > 0)
                {
                    AlterStaminaGA alterStaminaGA = new AlterStaminaGA(playerAlterStaminaGA.Amount, playerAlterStaminaGA.multiplyAmount, playerAlterStaminaGA.DynamicAmountInfo, playerAlterStaminaGA.passive, playerAlterStaminaGA.aditive, null, null, playerAlterStaminaGA.cardTargets, playerAlterStaminaGA.targetModeInfo);
                    alterStaminaGA.SourceEffect = playerAlterStaminaGA.SourceEffect;
                    alterStaminaGA.Actionner = playerAlterStaminaGA.Actionner;
                    alterStaminaGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(alterStaminaGA);
                }
            }
        }
    }
    
    private IEnumerator AlterCardCostPlayerPerformer(PlayerAlterCardCostGA playerAlterCardCostGA)
    {
        if (playerAlterCardCostGA.Actionner != null)
        {
            PermanentView Attacker = playerAlterCardCostGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (playerAlterCardCostGA.passive)
            {
                AlterCardCostGA alterCardCostGA = new AlterCardCostGA(playerAlterCardCostGA.Amount, playerAlterCardCostGA.multiplyAmount, playerAlterCardCostGA.DynamicAmountInfo, playerAlterCardCostGA.passive,null, playerAlterCardCostGA.targetModeInfo);
                alterCardCostGA.SourceEffect = playerAlterCardCostGA.SourceEffect;
                alterCardCostGA.Actionner = playerAlterCardCostGA.Actionner;
                alterCardCostGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(alterCardCostGA);
            }
            else
            {
                if (playerAlterCardCostGA.cardTargets != null && playerAlterCardCostGA.cardTargets.Count > 0)
                {
                    AlterCardCostGA alterCardCostGA = new AlterCardCostGA(playerAlterCardCostGA.Amount, playerAlterCardCostGA.multiplyAmount, playerAlterCardCostGA.DynamicAmountInfo, playerAlterCardCostGA.passive, playerAlterCardCostGA.cardTargets, playerAlterCardCostGA.targetModeInfo);
                    alterCardCostGA.SourceEffect = playerAlterCardCostGA.SourceEffect;
                    alterCardCostGA.Actionner = playerAlterCardCostGA.Actionner;
                    alterCardCostGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(alterCardCostGA);
                }
            }
        }
    }

    private IEnumerator AlterPowerGridPlayerPerformer(PlayerAlterPowerGridGA playerAlterPowerGridGA)
    {
        if (playerAlterPowerGridGA.Actionner != null)
        {
            PermanentView Attacker = playerAlterPowerGridGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            AlterPowerGridGA alterPowerGridGA = new AlterPowerGridGA(playerAlterPowerGridGA.Amount, playerAlterPowerGridGA.multiplyAmount, playerAlterPowerGridGA.DynamicAmountInfo);
            alterPowerGridGA.SourceEffect = playerAlterPowerGridGA.SourceEffect;
            alterPowerGridGA.Actionner = playerAlterPowerGridGA.Actionner;
            alterPowerGridGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(alterPowerGridGA);
        }
    }

    private IEnumerator PlayerAddACopyPlayerPerformer(PlayerAddACopyGa playerAddACopyGa)
    {
        if (playerAddACopyGa.Actionner != null)
        {
            PermanentView Attacker = playerAddACopyGa.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            AddACopyGa addACopyGa = new AddACopyGa(playerAddACopyGa.Amount, playerAddACopyGa.multiplyAmount, playerAddACopyGa.DynamicAmountInfo, playerAddACopyGa.AffectedSide, playerAddACopyGa.TypeOfCopy);
            addACopyGa.SourceEffect = playerAddACopyGa.SourceEffect;
            addACopyGa.Actionner = playerAddACopyGa.Actionner;
            addACopyGa.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(addACopyGa);
        }
    }

    private IEnumerator LifeLossPlayerPerformer(PlayerLifeLossGA playerLifeLossGA)
    {
        if (playerLifeLossGA.Actionner != null)
        {
            PermanentView Attacker = playerLifeLossGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (playerLifeLossGA.playerTargets != null && playerLifeLossGA.playerTargets.Count > 0)
            {
                LifeLossGA lifeLossGA = new LifeLossGA(playerLifeLossGA.Amount, playerLifeLossGA.multiplyAmount, playerLifeLossGA.DynamicAmountInfo, playerLifeLossGA.playerTargets, null);
                lifeLossGA.SourceEffect = playerLifeLossGA.SourceEffect;
                lifeLossGA.Actionner = playerLifeLossGA.Actionner;
                lifeLossGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(lifeLossGA);
            }
            if (playerLifeLossGA.enemyTargets != null && playerLifeLossGA.enemyTargets.Count > 0)
            {
                LifeLossGA lifeLossGA = new LifeLossGA(playerLifeLossGA.Amount, playerLifeLossGA.multiplyAmount, playerLifeLossGA.DynamicAmountInfo, null, playerLifeLossGA.enemyTargets);
                lifeLossGA.SourceEffect = playerLifeLossGA.SourceEffect;
                lifeLossGA.Actionner = playerLifeLossGA.Actionner;
                lifeLossGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(lifeLossGA);
            }
        }
    }

    private IEnumerator DisablePlayerPerformer(PlayerDisableGA playerDisableGA)
    {
        if (playerDisableGA.Actionner != null)
        {
            PermanentView Attacker = playerDisableGA.Actionner.GetComponent<PermanentView>();
            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (playerDisableGA.playerTargets != null && playerDisableGA.playerTargets.Count > 0)
            {
                DisableGA disableGA = new DisableGA(playerDisableGA.playerTargets, null);
                disableGA.SourceEffect = playerDisableGA.SourceEffect;
                disableGA.Actionner = playerDisableGA.Actionner;
                disableGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(disableGA);
            }
            if (playerDisableGA.enemyTargets != null && playerDisableGA.enemyTargets.Count > 0)
            {
                DisableGA disableGA = new DisableGA(null, playerDisableGA.enemyTargets);
                disableGA.SourceEffect = playerDisableGA.SourceEffect;
                disableGA.Actionner = playerDisableGA.Actionner;
                disableGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(disableGA);
            }
        }
    }

    private IEnumerator EnablePlayerPerformer(PlayerEnableGA playerEnableGA)
    {
        if (playerEnableGA.Actionner != null)
        {
            PermanentView Attacker = playerEnableGA.Actionner.GetComponent<PermanentView>();
            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            if (playerEnableGA.playerTargets != null && playerEnableGA.playerTargets.Count > 0)
            {
                EnableGA enableGA = new EnableGA(playerEnableGA.playerTargets, null);
                enableGA.SourceEffect = playerEnableGA.SourceEffect;
                enableGA.Actionner = playerEnableGA.Actionner;
                enableGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(enableGA);
            }
            if (playerEnableGA.enemyTargets != null && playerEnableGA.enemyTargets.Count > 0)
            {
                EnableGA enableGA = new EnableGA(null, playerEnableGA.enemyTargets);
                enableGA.SourceEffect = playerEnableGA.SourceEffect;
                enableGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(enableGA);
            }
        }
    }

    private IEnumerator GainHPEnemyPerformer(PlayerGainLifeGA playerGainLifeGA)
    {
        if (playerGainLifeGA.Actionner != null)
        {
            PermanentView Attacker = playerGainLifeGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y + 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);
            if (playerGainLifeGA.passive)
            {
                GainLifeGA gainLifeGA = new GainLifeGA(playerGainLifeGA.Amount, playerGainLifeGA.multiplyAmount, playerGainLifeGA.DynamicAmountInfo, playerGainLifeGA.passive, playerGainLifeGA.aditive, null, null, playerGainLifeGA.targetModeInfo);
                gainLifeGA.SourceEffect = playerGainLifeGA.SourceEffect;
                gainLifeGA.Actionner = playerGainLifeGA.Actionner;
                gainLifeGA.ActivateToolTip = false;
                ActionSystem.Instance.AddReaction(gainLifeGA);
            }
            else
            {
                if (playerGainLifeGA.playerTargets != null && playerGainLifeGA.playerTargets.Count > 0)
                {
                    GainLifeGA gainLifeGA = new GainLifeGA(playerGainLifeGA.Amount, playerGainLifeGA.multiplyAmount, playerGainLifeGA.DynamicAmountInfo, playerGainLifeGA.passive, playerGainLifeGA.aditive, playerGainLifeGA.playerTargets, null, null);
                    gainLifeGA.SourceEffect = playerGainLifeGA.SourceEffect;
                    gainLifeGA.Actionner = playerGainLifeGA.Actionner;
                    gainLifeGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(gainLifeGA);                    
                }

                if (playerGainLifeGA.enemyTargets != null && playerGainLifeGA.enemyTargets.Count > 0)
                {
                    GainLifeGA gainLifeGA = new GainLifeGA(playerGainLifeGA.Amount, playerGainLifeGA.multiplyAmount, playerGainLifeGA.DynamicAmountInfo, playerGainLifeGA.passive, playerGainLifeGA.aditive, null, playerGainLifeGA.enemyTargets, null);
                    gainLifeGA.SourceEffect = playerGainLifeGA.SourceEffect;
                    gainLifeGA.Actionner = playerGainLifeGA.Actionner;
                    gainLifeGA.ActivateToolTip = false;
                    ActionSystem.Instance.AddReaction(gainLifeGA);                    
                }
                    
            }
        }
    }

    private IEnumerator InvocPPerformer(InvocPGA invocPGA)
    {
        if (invocPGA.Actionner != null)
        {
            PermanentView Attacker = invocPGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y - 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            InvocGA invocGA = new(invocPGA.Amount, invocPGA.multiplyAmount, invocPGA.DynamicAmountInfo, invocPGA.CardsToInvoc, invocPGA.EnemyToInvoc);
            invocGA.SourceEffect = invocPGA.SourceEffect;
            invocGA.Actionner = invocPGA.Actionner;
            invocGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(invocGA);
        }
    }

    private IEnumerator SacPPerformer(SacPGA sacPGA)
    {
        if (sacPGA.Actionner != null)
        {
            PermanentView Attacker = sacPGA.Actionner.GetComponent<PermanentView>();

            Tween tween = Attacker.transform.DOMoveY(Attacker.transform.position.y - 1f, 0.25f);
            yield return tween.WaitForCompletion();
            Attacker.transform.DOMoveY(Attacker.InitialPosition.y, 0.35f);

            SacGA sacGA = new(sacPGA.playerTargets, sacPGA.enemyTargets);
            sacGA.SourceEffect = sacPGA.SourceEffect;
            sacGA.Actionner = sacPGA.Actionner;
            sacGA.ActivateToolTip = false;
            ActionSystem.Instance.AddReaction(sacGA);
        }
    }

    private void BeforeAttackPreReaction(AttackEnemyGA attackEnemyGA)
    {
        if (attackEnemyGA.Actionner != null)
        {
            PermanentView Attacker = attackEnemyGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeHealPreReaction(HealPlayerGA healPlayerGA)
    {
        if (healPlayerGA.Actionner != null)
        {
            PermanentView Attacker = healPlayerGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeArmorPreReaction(ArmorPlayerGA ArmorPlayerGA)
    {
        if (ArmorPlayerGA.Actionner != null)
        {
            PermanentView Attacker = ArmorPlayerGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeShieldPreReaction(ShieldPlayerGA shieldPlayerGA)
    {
        if (shieldPlayerGA.Actionner != null)
        {
            PermanentView Attacker = shieldPlayerGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeAlterPreReaction(PlayerAlterPowerGA playerAlterPowerGA)
    {
        if (playerAlterPowerGA.Actionner != null)
        {
            PermanentView Attacker = playerAlterPowerGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeAlterStamPreReaction(PlayerAlterStaminaGA playerAlterStaminaGA)
    {
        if (playerAlterStaminaGA.Actionner != null)
        {
            PermanentView Attacker = playerAlterStaminaGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeAlterCardCostPreReaction(PlayerAlterCardCostGA playerAlterCardCostGA)
    {
        if (playerAlterCardCostGA.Actionner != null)
        {
            PermanentView Attacker = playerAlterCardCostGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeLifeLossPreReaction(PlayerLifeLossGA playerLifeLossGA)
    {
        if (playerLifeLossGA.Actionner != null)
        {
            PermanentView Attacker = playerLifeLossGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeGainHPPreReaction(PlayerGainLifeGA playerGainLifeGA)
    {
        if (playerGainLifeGA.Actionner != null)
        {
            PermanentView Attacker = playerGainLifeGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeInvocPPerformerPreReaction(InvocPGA invocPGA)
    {
        if (invocPGA.Actionner != null)
        {
            PermanentView Attacker = invocPGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }
    
    private void BeforeSacPPerformerPreReaction(SacPGA sacPGA)
    {
        if (sacPGA.Actionner != null)
        {
            PermanentView Attacker = sacPGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }
    
    private void BeforeUnShieldPPerformerPreReaction(PlayerUnShieldGA playerUnShieldGA)
    {
        if (playerUnShieldGA.Actionner != null)
        {
            PermanentView Attacker = playerUnShieldGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }
    
    private void BeforeRefreshPPerformerPreReaction(PlayerRefreshGA playerRefreshGA)
    {
        if (playerRefreshGA.Actionner != null)
        {
            PermanentView Attacker = playerRefreshGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeRetrieveExhaustedPPerformerPreReaction(PlayerRetrieveExhaustedGA playerRetrieveExhaustedGA)
    {
        if (playerRetrieveExhaustedGA.Actionner != null)
        {
            PermanentView Attacker = playerRetrieveExhaustedGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeExhaustedPPerformerPreReaction(PlayerExhaustGA playerExhaustGA)
    {
        if (playerExhaustGA.Actionner != null)
        {
            PermanentView Attacker = playerExhaustGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }
    
    private void BeforeAlterPowerGridPPerformerPreReaction(PlayerAlterPowerGridGA playerAlterPowerGridGA)
    {
        if (playerAlterPowerGridGA.Actionner != null)
        {
            PermanentView Attacker = playerAlterPowerGridGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }
    
    private void BeforeAddACopyPPerformerPreReaction(PlayerAddACopyGa playerAddACopyGa)
    {
        if (playerAddACopyGa.Actionner != null)
        {
            PermanentView Attacker = playerAddACopyGa.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }

    private void BeforeDisablePPerformerPreReaction(PlayerDisableGA playerDisableGA)
    {
        if (playerDisableGA.Actionner != null)
        {
            PermanentView Attacker = playerDisableGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }
    
    private void BeforeEnablePPerformerPreReaction(PlayerEnableGA playerEnableGA)
    {
        if (playerEnableGA.Actionner != null)
        {
            PermanentView Attacker = playerEnableGA.Actionner.GetComponent<PermanentView>();
            Attacker.SetPosition(Attacker.transform.position);
        }
    }
}
