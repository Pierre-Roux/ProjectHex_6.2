using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardSystem : Singleton<CardSystem>
{
    [SerializeField] public HandView handView;
    [SerializeField] private Transform drawPilePoint;
    [SerializeField] private Transform discardPilePoint;

    [SerializeField] private DeckView DrawDeck;
    [SerializeField] private DeckView DiscardDeck;

    [SerializeField] public GameObject ScryPanel;
    [SerializeField] public GameObject HideScryPanelBtn;
    [SerializeField] public GameObject ScryPanelContent;

    [SerializeField] public GameObject ChoicePanel;
    [SerializeField] public GameObject HideChoicePanelBtn;
    [SerializeField] public GameObject ChoicePanelContent;
    [SerializeField] public GameObject MonoChoiceButtons;

    [SerializeField] public GameObject PayXPanel;
    [SerializeField] public TMP_Text PayXCounter;
    [SerializeField] public Transform CardTamponPoint;

    [SerializeField] public ScrollRect ScryScrollRect;

    [HideInInspector] public List<CardView> ScryCardViews;
    [HideInInspector] public Effect EffectChoosed;
    [HideInInspector] public CardView PayXCardView;
    [HideInInspector] public bool IsPayXValidate;
    [HideInInspector] public int PayXValue;
    [HideInInspector] public int MaxHandCount;
    [HideInInspector] public int NBCardDrawAtStartTurn;
    
    public List<Card> drawPile = new();
    public List<Card> discardPile = new();
    public List<Card> hand = new();
    public List<Card> ExhaustPile = new();

    void OnEnable()
    {
        ActionSystem.AttachPerformer<DrawCardsGA>(DrawCardsPerformer);
        ActionSystem.AttachPerformer<DiscardAllCardsGA>(DiscardAllCardsPerformer);
        ActionSystem.AttachPerformer<DrawOnceGA>(DrawOncePerformer);
        ActionSystem.AttachPerformer<DiscardOnceGA>(DiscardOncePerformer);
        ActionSystem.AttachPerformer<PlayCardGA>(PlayCardPerformer);
        ActionSystem.AttachPerformer<DeckShuffleGA>(DeckShuffleGA);
        ActionSystem.SubscribeReaction<DrawCardsGA>(UpdateHandAuraVisual, ReactionTiming.POST);
        ActionSystem.SubscribeReaction<EndPlayerTurnGA>(EndPlayerTurnPreReaction, ReactionTiming.PRE);
        

    }

    void OnDisable()
    {
        ActionSystem.DetachPerformer<DrawCardsGA>();
        ActionSystem.DetachPerformer<DiscardAllCardsGA>();
        ActionSystem.DetachPerformer<DrawOnceGA>();
        ActionSystem.DetachPerformer<DiscardOnceGA>();
        ActionSystem.DetachPerformer<PlayCardGA>();
        ActionSystem.DetachPerformer<DeckShuffleGA>();
        ActionSystem.UnsubscribeReaction<DrawCardsGA>(UpdateHandAuraVisual, ReactionTiming.POST);
        ActionSystem.UnsubscribeReaction<EndPlayerTurnGA>(EndPlayerTurnPreReaction, ReactionTiming.PRE);

    }

    void Start()
    {
        DOTween.Init();
        DOTween.SetTweensCapacity(200, 10);
    }

    // DECK Setup

    public void Setup(List<CardData> deckdata)
    {
        foreach (var cardData in deckdata)
        {
            Card card = new(cardData);
            drawPile.Add(card);
        }
        UpdatePiles();
    }

    // PERFORMERS

    private IEnumerator DeckShuffleGA(DeckShuffleGA deckShuffleGA)
    {
        EventInfo eventInfo = new EventInfo(Events.WhenShuffle);
        TriggerEventGA triggerEventGA = new(eventInfo, null, null, null);
        ActionSystem.Instance.AddReaction(triggerEventGA);
        drawPile.Shuffle();
        yield return null;
    }
    private IEnumerator DrawOncePerformer(DrawOnceGA drawOnceGA)
    {
        if (drawOnceGA.CardToDrawCount == 0)
            yield break;

        if (drawPile.Count == 0)
        {
            RefillDeck();
            drawPile.Shuffle();

            EventInfo eventInfo = new EventInfo(Events.WhenShuffle);
            TriggerEventGA triggerEventGA = new(eventInfo, null, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            if (drawPile.Count == 0)
                yield break;
        }

        yield return DrawCard(drawOnceGA.CountAsDiscard);

        drawOnceGA.CardToDrawCount -= 1;

        if (drawOnceGA.CardToDrawCount > 0)
        {
            ActionSystem.Instance.AddReaction(new DrawOnceGA(drawOnceGA.CardToDrawCount, drawOnceGA.CountAsDiscard));
        }
    }
    private IEnumerator DrawCardsPerformer(DrawCardsGA drawCardsGA)
    {
        if (drawCardsGA.DynamicAmountInfo.DynamicAmount != DynamicAmount.NULL)
        {
            if (drawCardsGA.Actionner == null)
            {
                if (drawCardsGA.CardActionner != null)
                {
                    drawCardsGA.Amount = TargetSystem.Instance.GetDynamicAmount(drawCardsGA.DynamicAmountInfo, null, null, drawCardsGA.CardActionner);
                }
                else
                {
                    drawCardsGA.Amount = TargetSystem.Instance.GetDynamicAmount(drawCardsGA.DynamicAmountInfo, null, null);
                }
            }
            else if (drawCardsGA.Actionner.GetComponent<PermanentView>() != null)
            {
                drawCardsGA.Amount = TargetSystem.Instance.GetDynamicAmount(drawCardsGA.DynamicAmountInfo, drawCardsGA.Actionner.GetComponent<PermanentView>(), null);
            }
            else
            {
                drawCardsGA.Amount = TargetSystem.Instance.GetDynamicAmount(drawCardsGA.DynamicAmountInfo, null, drawCardsGA.Actionner.GetComponent<EnemySlotView>());
            }
        }

        ActionSystem.Instance.AddReaction(new DrawOnceGA(drawCardsGA.Amount, drawCardsGA.countAsDraw_INGAME));
        yield return null;
    }

    private IEnumerator DrawCard(bool countAsDraw_INGAME)
    {
        //float FinalTime = 0;
        //FinalTime = Time.time;
        if (hand.Count < MaxHandCount)
        {
            TriggerEventGA triggerEventGA;
            EventInfo eventInfo;
            CounterTypeInfo counterTypeInfo;

            Card card = drawPile.Draw();
            UpdatePiles();

            if (hand.Count == 0)
            {
                eventInfo = new EventInfo(Events.HandNoLongerEmpty);
                triggerEventGA = new(eventInfo, null, null, null);
                ActionSystem.Instance.AddReaction(triggerEventGA);
            }

            hand.Add(card);

            if (hand.Count == MaxHandCount)
            {
                eventInfo = new EventInfo(Events.HandFull);
                triggerEventGA = new(eventInfo, null, null, null);
                ActionSystem.Instance.AddReaction(triggerEventGA);
            }

            CardView cardView = CardViewCreator.Instance.CreateCardView(card, drawPilePoint.position, drawPilePoint.rotation);

            if (countAsDraw_INGAME)
            {
                counterTypeInfo = new CounterTypeInfo(true, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.CardsDraw);
                CounterSystem.Instance.Add(counterTypeInfo);

                eventInfo = new EventInfo(Events.WhenGlobalCounter);
                triggerEventGA = new(eventInfo, counterTypeInfo, null, null, null);
                ActionSystem.Instance.AddReaction(triggerEventGA);

                eventInfo = new EventInfo(Events.WhenInternCounter);
                triggerEventGA = new(eventInfo, counterTypeInfo, null, null, null);
                ActionSystem.Instance.AddReaction(triggerEventGA);

                counterTypeInfo = new CounterTypeInfo(false, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.CardsDraw);
                CounterSystem.Instance.Add(counterTypeInfo);

                eventInfo = new EventInfo(Events.WhenGlobalCounter);
                triggerEventGA = new(eventInfo, counterTypeInfo, null, null, null);
                ActionSystem.Instance.AddReaction(triggerEventGA);

                eventInfo = new EventInfo(Events.WhenInternCounter);
                triggerEventGA = new(eventInfo, counterTypeInfo, null, null, null);
                ActionSystem.Instance.AddReaction(triggerEventGA);
            }
            
            eventInfo = new EventInfo(Events.WhenDraw);
            triggerEventGA = new(eventInfo, null, cardView.Card);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.OnSelfDraw);
            triggerEventGA = new(eventInfo, null, cardView.Card);
            ActionSystem.Instance.AddReaction(triggerEventGA);


            if (!AudioManager.Instance.IsValid(card.DrawCardSound))
            {
                RuntimeManager.PlayOneShot(AudioManager.Instance.DrawCardSound);
            }
            else
            {
                RuntimeManager.PlayOneShot(card.DrawCardSound);
            }

            yield return handView.AddCard(cardView);
        }

    }

    public IEnumerator GainCard(Card card)
    {
        if (hand.Count < MaxHandCount)
        {
            TriggerEventGA triggerEventGA;
            EventInfo eventInfo;

            if (hand.Count == 0)
            {
                eventInfo = new EventInfo(Events.HandNoLongerEmpty);
                triggerEventGA = new(eventInfo, null, null, null);
                ActionSystem.Instance.AddReaction(triggerEventGA);
            }

            hand.Add(card);

            if (hand.Count == MaxHandCount)
            {
                eventInfo = new EventInfo(Events.HandFull);
                triggerEventGA = new(eventInfo, null, null, null);
                ActionSystem.Instance.AddReaction(triggerEventGA);
            }

            CardView cardView = CardViewCreator.Instance.CreateCardView(card, drawPilePoint.position, drawPilePoint.rotation);        

            if (!AudioManager.Instance.IsValid(card.DrawCardSound))
            {
                RuntimeManager.PlayOneShot(AudioManager.Instance.DrawCardSound);
            }
            else
            {
                RuntimeManager.PlayOneShot(card.DrawCardSound);
            }

            yield return handView.AddCard(cardView);
        }

    }

    private void RefillDeck()
    {
        drawPile.AddRange(discardPile);
        discardPile.Clear();
        UpdatePiles();
    }

    private IEnumerator DiscardOncePerformer(DiscardOnceGA discardOnceGA)
    {
        if (discardOnceGA.RestCardView == null || discardOnceGA.RestCardView.Count == 0)
            yield break;

        CardView cv = discardOnceGA.RestCardView[0];

        if (!discardOnceGA.CountAsDiscard)
        {
            // Test si la carte possède retain pour ne pas la défausser en fin de tour
            if (cv.Card.KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.Retain) == null)
            {
                yield return DiscardCard(cv, discardOnceGA.CountAsDiscard);

                handView.RemoveCard(cv.Card);
                hand.Remove(cv.Card);                 
            }                
        }
        else
        {
            yield return DiscardCard(cv, discardOnceGA.CountAsDiscard);

            handView.RemoveCard(cv.Card);
            hand.Remove(cv.Card);              
        }

        discardOnceGA.RestCardView.RemoveAt(0);

        if (discardOnceGA.RestCardView.Count > 0)
        {
            ActionSystem.Instance.AddReaction(
                new DiscardOnceGA(discardOnceGA.RestCardView, discardOnceGA.CountAsDiscard)
            );
        }
        yield return null;
    }
    
    private IEnumerator DiscardAllCardsPerformer(DiscardAllCardsGA discardAllCardsGA)
    {
        List<CardView> cardViewsToDiscard = new();
        foreach (Card card in hand)
        {
            cardViewsToDiscard.Add(handView.GetCardView(card));
        }

        DiscardOnceGA discardOnceGA = new(cardViewsToDiscard,discardAllCardsGA.CountAsDiscard);
        ActionSystem.Instance.AddReaction(discardOnceGA);

        yield return null;
    }

    public IEnumerator DiscardCard(CardView cardView, bool countAsDiscard_INGAME)
    {
        EventInfo eventInfo;
        CounterTypeInfo counterTypeInfo;
        TriggerEventGA triggerEventGA;

        if (countAsDiscard_INGAME)
        {
            counterTypeInfo = new CounterTypeInfo(true, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.CardsDiscard);
            CounterSystem.Instance.Add(counterTypeInfo);

            eventInfo = new EventInfo(Events.WhenGlobalCounter);
            triggerEventGA = new(eventInfo, counterTypeInfo, cardView.Card, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenInternCounter);
            triggerEventGA = new(eventInfo, counterTypeInfo, cardView.Card, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            counterTypeInfo = new CounterTypeInfo(false, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.CardsDiscard);
            CounterSystem.Instance.Add(counterTypeInfo);

            eventInfo = new EventInfo(Events.WhenGlobalCounter);
            triggerEventGA = new(eventInfo, counterTypeInfo, cardView.Card, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenInternCounter);
            triggerEventGA = new(eventInfo, counterTypeInfo, cardView.Card, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.OnSelfDiscard);
            triggerEventGA = new(eventInfo, null, cardView.Card);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenDiscard);
            triggerEventGA = new(eventInfo, null, cardView.Card);
            ActionSystem.Instance.AddReaction(triggerEventGA);
        }

        if (cardView != null)
        {
            if (cardView.Card != null)
            {
                if (!AudioManager.Instance.IsValid(cardView.Card.DiscardCardSound))
                {
                    RuntimeManager.PlayOneShot(AudioManager.Instance.DiscardCardSound);
                }
                else
                {
                    RuntimeManager.PlayOneShot(cardView.Card.DiscardCardSound);
                }

                cardView.Card.RefCardView = null;
                cardView.transform.DOScale(Vector3.zero, 0.15f);
                Tween tween = cardView.transform.DOMove(discardPilePoint.position, 0.15f);
                yield return tween.WaitForCompletion();
                discardPile.Add(cardView.Card);
                UpdatePiles();
                DOTween.Kill(cardView.gameObject);
                Destroy(cardView.gameObject);
            }
        }
        
        if (hand.Count == 0)
        {
            eventInfo = new EventInfo(Events.EmptyHanded);
            triggerEventGA = new(eventInfo,null,null,null);
            ActionSystem.Instance.AddReaction(triggerEventGA);            
        }
    }

    public IEnumerator BanishCard(CardView cardView, bool countAsBanish_INGAME)
    {
        EventInfo eventInfo;
        CounterTypeInfo counterTypeInfo;
        TriggerEventGA triggerEventGA;

        if (countAsBanish_INGAME)
        {
            counterTypeInfo = new CounterTypeInfo(true, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.CardsExhaust);
            CounterSystem.Instance.Add(counterTypeInfo);

            eventInfo = new EventInfo(Events.WhenGlobalCounter);
            triggerEventGA = new(eventInfo, counterTypeInfo, cardView.Card, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenInternCounter);
            triggerEventGA = new(eventInfo, counterTypeInfo, cardView.Card, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            counterTypeInfo = new CounterTypeInfo(false, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.CardsExhaust);
            CounterSystem.Instance.Add(counterTypeInfo);

            eventInfo = new EventInfo(Events.WhenGlobalCounter);
            triggerEventGA = new(eventInfo, counterTypeInfo, cardView.Card, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenInternCounter);
            triggerEventGA = new(eventInfo, counterTypeInfo, cardView.Card, null, null);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.OnSelfExaust);
            triggerEventGA = new(eventInfo, null, cardView.Card);
            ActionSystem.Instance.AddReaction(triggerEventGA);

            eventInfo = new EventInfo(Events.WhenExaust);
            triggerEventGA = new(eventInfo, null, cardView.Card);
            ActionSystem.Instance.AddReaction(triggerEventGA);
        }

        if (cardView != null)
        {
            if (cardView.Card != null)
            {
                if (!AudioManager.Instance.IsValid(cardView.Card.DiscardCardSound))
                {
                    RuntimeManager.PlayOneShot(AudioManager.Instance.DiscardCardSound);
                }
                else
                {
                    RuntimeManager.PlayOneShot(cardView.Card.DiscardCardSound);
                }

                cardView.Card.RefCardView = null;
                Tween tween = cardView.transform.DOScale(Vector3.zero, 0.3f);
                yield return tween.WaitForCompletion();
                ExhaustPile.Add(cardView.Card);
                UpdatePiles();
                DOTween.Kill(cardView.gameObject);
                Destroy(cardView.gameObject);
            }
        }
        
        if (hand.Count == 0)
        {
            eventInfo = new EventInfo(Events.EmptyHanded);
            triggerEventGA = new(eventInfo,null,null,null);
            ActionSystem.Instance.AddReaction(triggerEventGA);            
        }
    }

    public IEnumerator DestroyCard(CardView cardView)
    {
        Tween tween = cardView.transform.DOScale(Vector3.zero, 0.15f);
        yield return tween.WaitForCompletion();
        DOTween.Kill(cardView.gameObject);
        Destroy(cardView.gameObject);
    }


    private IEnumerator PlayCardPerformer(PlayCardGA playCardGA)
    {
        EventInfo eventInfo;
        CounterTypeInfo counterTypeInfo;
        TriggerEventGA triggerEventGA;

        //Gestion des events de counter interne et globaux
        counterTypeInfo = new CounterTypeInfo(true, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.SpellCast);
        CounterSystem.Instance.Add(counterTypeInfo);

        eventInfo = new EventInfo(Events.WhenGlobalCounter);
        triggerEventGA = new(eventInfo, counterTypeInfo, playCardGA.CardView.Card, null, null);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        eventInfo = new EventInfo(Events.WhenInternCounter);
        triggerEventGA = new(eventInfo, counterTypeInfo, playCardGA.CardView.Card, null, null);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        counterTypeInfo = new CounterTypeInfo(false, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.SpellCast);
        CounterSystem.Instance.Add(counterTypeInfo);

        eventInfo = new EventInfo(Events.WhenGlobalCounter);
        triggerEventGA = new(eventInfo, counterTypeInfo, playCardGA.CardView.Card, null, null);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        eventInfo = new EventInfo(Events.WhenInternCounter);
        triggerEventGA = new(eventInfo, counterTypeInfo, playCardGA.CardView.Card, null, null);
        ActionSystem.Instance.AddReaction(triggerEventGA);

        eventInfo = new EventInfo(Events.WhenPlayType, Enemy_Player_ENUM.Player, KeyWordType.SpellCard);
        triggerEventGA = new(eventInfo, null, playCardGA.CardView.Card);

        ActionSystem.Instance.AddReaction(triggerEventGA);

        if (!AudioManager.Instance.IsValid(playCardGA.CardView.Card.PlayCardSound))
        {
            RuntimeManager.PlayOneShot(AudioManager.Instance.PlayCardSound);
        }
        else
        {
            RuntimeManager.PlayOneShot(playCardGA.CardView.Card.PlayCardSound);
        }

        if (!AudioManager.Instance.IsValid(playCardGA.CardView.Card.PlaySpellSound))
        {
            RuntimeManager.PlayOneShot(AudioManager.Instance.PlaySpellSound);
        }
        else
        {
            RuntimeManager.PlayOneShot(playCardGA.CardView.Card.PlaySpellSound);
        }

        hand.Remove(playCardGA.CardView.Card);
        CardView cardView = handView.RemoveCard(playCardGA.CardView.Card);
        if (!playCardGA.CardView.Card.Banish)
        {
            yield return DiscardCard(cardView, false);
        }
        else
        {
            yield return BanishCard(cardView, false);
        }
        
        SpendManaGA spendManaGA = new(playCardGA.CardView.CurrentCost);
        ActionSystem.Instance.AddReaction(spendManaGA);

        List<CopyVarGroup> copyVarGroup = null;
        List<CopyVarGroup> copyVarGroupUsed = new();
        int nbCopie = 1;
        if (copyVarGroup != null)
        {
            foreach (CopyVarGroup SubVarGroup in copyVarGroup)
            {
                if (SubVarGroup.Conditions.Count == 0)
                {
                    nbCopie += SubVarGroup.value;
                    copyVarGroupUsed.Add(SubVarGroup);
                }
                else
                {
                    if (ConditionSystem.Instance.TestCondition(SubVarGroup.Conditions, playCardGA.CardView.Card, null, null, playCardGA.CardView.Card))
                    {
                        nbCopie += SubVarGroup.value;
                        copyVarGroupUsed.Add(SubVarGroup);
                    }
                }
            }
        }
        
        for (int i = 0; i < nbCopie; i++)
        {
            GameEventSystem.Instance.ManageEffects(playCardGA.CardView.Card, null, null);
        }

        foreach (CopyVarGroup varGroup in copyVarGroupUsed)
        {
            //CombatSystem.Instance.RemoveCopyGroup(CopyTokenType.Spell, Enemy_Player_ENUM.Player, varGroup);
        }
    }

    public IEnumerator InsertCard(CardView card)
    {
        yield return DiscardCard(card, false);
    }

    public void ShowScryPanel(List<Card> cards)
    {
        DisplayScryCards(cards);
        ScryPanel.SetActive(true);
        HideScryPanelBtn.SetActive(true);
        CombatSystem.Instance.Interactable = false;
    }

    public void HideScryPanel()
    {
        ScryPanel.SetActive(false);
        HideScryPanelBtn.SetActive(false);
        CombatSystem.Instance.Interactable = true;
    }

    public void ShowMonoChoiceButtons()
    {
        MonoChoiceButtons.SetActive(true);
    }

    public void HideMonoChoiceButtons()
    {
        MonoChoiceButtons.SetActive(false);
    }
    
    public void MonoChoiceUnvalidate()
    {
        ZZZ_EmptyEffect ZZZ_EmptyEffect = new();
        EffectChoosed = ZZZ_EmptyEffect;
    }

    public void ShowChoicePanel(List<Effect> effects, bool SelectMode)
    {
        DisplayChoiceCards(effects,SelectMode);
        ChoicePanel.SetActive(true);
        HideChoicePanelBtn.SetActive(true);
        CombatSystem.Instance.Interactable = false;
    }
    
    public void HideChoicePanel()
    {
        ChoicePanel.SetActive(false);
        HideChoicePanelBtn.SetActive(false);
        CombatSystem.Instance.Interactable = true;
    }

    public void DisplayScryCards(List<Card> CardsToDisplay)
    {
        CleanScryPanel();
        foreach (var card in CardsToDisplay)
        {
            CardView cardView = CardViewCreator.Instance.CreateUICardView(card, Vector3.zero, Quaternion.identity, ScryPanelContent.transform);
            cardView.IsScryCard = true;
            ScryCardViews.Add(cardView);
        }
    }

    public void DisplayChoiceCards(List<Effect> effectsToDisplay, bool SelectMode)
    {
        CleanChoicePanel();
        foreach (var effect in effectsToDisplay)
        {
            Card cardVisual = null;
            if (effect.Actionner != null)
            {
                if (effect.Actionner.GetComponent<PermanentView>() != null)
                {
                    cardVisual = effect.Actionner.GetComponent<PermanentView>().CardReferenceArchive;
                }
                else if (effect.Actionner.GetComponent<EnemySlotView>() != null)
                {
                    //Pas de card pour les enemy :/
                    //cardVisual = effect.Actionner.GetComponent<EnemySlotView>().;
                }
            }
            else if (effect.CardActionner != null)
            {
                cardVisual = effect.CardActionner;
            }

            CardView cardView = CardViewCreator.Instance.CreateUICardView(cardVisual, Vector3.zero, Quaternion.identity, ChoicePanelContent.transform);
            cardView.IsChoiceCard = true;
            cardView.EffectHolder = effect;
            cardView.EffectHolder.Actionner = effect.Actionner;
            cardView.EffectHolder.CardActionner = effect.CardActionner;

            if (effect.ActivateLeft == 0 && SelectMode)
            {
                cardView.UnvalidChoiceCard();
            }

            if (effect?.EffectTargetLimitations != null && effect.EffectTargetLimitations.Count > 0)
            {
                if (effect.MultiHit < 1) effect.MultiHit = 1;
                if (!TargetSystem.Instance.limitationHasEnoughtTarget(effect.EffectTargetLimitations, effect.EffectTargetNumber, effect.MultiHit, false))
                {
                    cardView.UnvalidChoiceCard();
                }
            }
        }
    }

    public void CleanScryPanel()
    {
        foreach (Transform child in ScryPanelContent.transform)
            Destroy(child.gameObject);

        ScryCardViews.Clear();
    }

    public void CleanChoicePanel()
    {
        foreach (Transform child in ChoicePanelContent.transform)
            Destroy(child.gameObject);
    }

    public IEnumerator PutCardViewOnSide(CardView cardView)
    {
        Tween tween = cardView.gameObject.transform.DOMove(new Vector3 (CardTamponPoint.position.x,CardTamponPoint.position.y, 0f),0.25f);
        yield return tween.WaitForCompletion();
    }

    public void PayXPlus()
    {
        if (PayXCardView != null)
        {
            if (ManaSystem.Instance.currentMana - PayXCardView.Card.cost + PayXCardView.Card.BonusCost - 1 >= 0)
            {
                int value = int.Parse(PayXCounter.text);
                value++;
                PayXCounter.text = value.ToString();
                ManaSystem.Instance.VisualsubtractMana(1);
            }
        }
        else
        {
            if (ManaSystem.Instance.currentMana - 1 >= 0)
            {
                int value = int.Parse(PayXCounter.text);
                value++;
                PayXCounter.text = value.ToString();
                ManaSystem.Instance.VisualsubtractMana(1);
            }            
        }
    }

    public void PayXMinus()
    {
        if (ManaSystem.Instance.currentMana + 1 <= ManaSystem.Instance.PayXInitialMana)
        {
            int value = int.Parse(PayXCounter.text);
            value--;
            PayXCounter.text = value.ToString();
            ManaSystem.Instance.VisualAddMana(1);
        }
    }

    public void PayXValidate()
    {
        if (PayXCardView != null)
        {
            PayXCardView.PayXValue = int.Parse(PayXCounter.text);
            int i = 0;
            PayXCounter.text = i.ToString();
            PayXCardView.IsPayXValidate = true;
        }
        else
        {
            PayXValue = int.Parse(PayXCounter.text);
            int i = 0;
            PayXCounter.text = i.ToString();
            IsPayXValidate = true;            
        }
    }
    
    public void PayXCancel()
    {
        ManaSystem.Instance.currentMana = ManaSystem.Instance.PayXInitialMana;
        ManaSystem.Instance.UpdateManaText();
        ManaSystem.Instance.Mana_Spent_Count -= int.Parse(PayXCounter.text);
        if (PayXCardView != null)
        {
            PayXCardView.PayXValue = -1;
            int i = 0;
            PayXCounter.text = i.ToString();
            PayXCardView.IsPayXValidate = true;
        }
        else
        {
            PayXValue = -1;
            int i = 0;
            PayXCounter.text = i.ToString();
            IsPayXValidate = true;            
        }
    }

    public IEnumerator ManagePayX(bool Canceled, System.Action<bool> onFinished, Effect effect = null, CardView cardview = null)
    {
        PayXPanel.SetActive(true);
        CombatSystem.Instance.Interactable = false;
        PayXValue = 0;
        ManaSystem.Instance.PayXInitialMana = ManaSystem.Instance.currentMana;

        if (cardview != null)
        {
            cardview.WhaitForPayX = true;
            cardview.PayXValue = 0;
            yield return StartCoroutine(PutCardViewOnSide(cardview));
        }

        while (!IsPayXValidate)
        {
            yield return null;
        }

        if (PayXValue != -1)
        {
            if (effect != null)
            {
                effect.PayXValue = PayXValue;
            }
            else if (cardview.Card != null)
            {
                cardview.Card.PayXValue = PayXValue;
                cardview.WhaitForPayX = false;
            }
        }
        else
        {
            if (effect != null)
            {
                effect.PayXValue = 0;
            }
            else if (cardview.Card != null)
            {
                cardview.Card.PayXValue = 0;
                cardview.WhaitForPayX = false;
            }
            Canceled = true;
        }

        IsPayXValidate = false;
        CombatSystem.Instance.Interactable = true;
        PayXCardView = null;
        PayXPanel.SetActive(false);

        onFinished?.Invoke(Canceled);
    }
    

    // REACTIONS
    private void UpdateHandAuraVisual(DrawCardsGA drawCardsGA)
    {
        foreach (Card card in hand)
        {
            if (card.RefCardView != null)
            {
                card.RefCardView.UpdateHandAuraVisual();
            }
        }        
    }

    private void EndPlayerTurnPreReaction(EndPlayerTurnGA endPlayerTurnGA)
    {
        DiscardAllCardsGA discardAllCardsGA = new(false);
        ActionSystem.Instance.AddReaction(discardAllCardsGA);
    }

    public void UpdatePiles()
    {
        DrawDeck.UpdateDeckData(drawPile);
        DiscardDeck.UpdateDeckData(discardPile);
    }
}
