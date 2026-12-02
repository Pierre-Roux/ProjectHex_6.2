using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class CardView : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler
{
    [Header("Params")]
    [SerializeField] public bool IsUI;
    [SerializeField] private float hoverScale = 1.5f;
    [SerializeField] private float HoverScaleAnimationSpeed = 10f;

    [SerializeField] public UniversalVisualEffects CardUniVisualEffect;

    [SerializeField] public TMP_Text cost;
    [SerializeField] public TMP_Text Title;
    [SerializeField] public TMP_Text Description;
    [SerializeField] public SpriteRenderer ImageSpriteRenderer;
    [SerializeField] public SpriteRenderer BackGroundSpriteRenderer;
    [SerializeField] public Image ImageUI;
    [SerializeField] public Image BackGroundImage;
    [SerializeField] public TMP_Text Life;
    [SerializeField] public TMP_Text Power;
    [SerializeField] public GameObject Wrapper;
    [SerializeField] private LayerMask DropAreaLayer;
    [SerializeField] private LayerMask DropDeckLayer;
    [SerializeField] private LayerMask DropDiscardLayer;

    [SerializeField] public EventReference CardSelectedSound;
    [SerializeField] public EventReference CardUnSelectedSound;

    [HideInInspector] public bool IsReward;
    [HideInInspector] public bool IsRemoveReward;
    [HideInInspector] public bool IsShopCard;
    [HideInInspector] public bool IsInfoCard;
    [HideInInspector] public bool IsDeckViewCard;
    [HideInInspector] public bool RewardTaken;
    [HideInInspector] public ShopSlot shopSlot;
    [HideInInspector] public bool isDragging = false;

    [HideInInspector] public int OriginalSortingOrder;

    [HideInInspector] public Card Card { get; private set; }

    [HideInInspector] public bool IsScryCard;
    [HideInInspector] public bool IsChoiceCard;
    [HideInInspector] public bool IsInvalidChoice;
    [HideInInspector] public bool IsPayXValidate;
    [HideInInspector] public bool WhaitForPayX;
    [HideInInspector] public int PayXValue;
    [HideInInspector] public Effect EffectHolder;

    [HideInInspector] public int CurrentCost;
    [HideInInspector] public int CurrentPower;
    [HideInInspector] public int CurrentLife;

    [HideInInspector] public SlotView slotView;
    [HideInInspector] public PermanentView GhostView;

    public void Setup(Card card)
    {
        if (TryGetComponent<SortingGroup>(out var sr))
        {
            OriginalSortingOrder = sr.sortingOrder;
        }

        Card = card;

        switch (Card.Rarity)
        {
            case 0 :
                if (Card.IsSpell)
                {
                    if (IsUI)
                    {
                        BackGroundImage.sprite = DataBase.Instance.CardViewSpellCommon;
                    }
                    else
                    {
                        BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewSpellCommon;
                    }
                }
                else
                {
                    if (IsUI)
                    {
                        if (Card.KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support) != null)
                        {
                            BackGroundImage.sprite = DataBase.Instance.CardViewSupportCommon;
                        }
                        else
                        {
                            BackGroundImage.sprite = DataBase.Instance.CardViewVesselCommon;
                        }
                    }
                    else
                    {
                        if (Card.KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support) != null)
                        {
                            
                            BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewSupportCommon;
                        }
                        else
                        {
                            BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewVesselCommon;
                        }
                    }                       
                }
            break;

            case 1 :
                if (Card.IsSpell)
                {
                    if (IsUI)
                    {
                        BackGroundImage.sprite = DataBase.Instance.CardViewSpellUnCommon;
                    }
                    else
                    {
                        BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewSpellUnCommon;
                    }
                }
                else
                {
                    if (IsUI)
                    {
                        if (Card.KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support) != null)
                        {
                            BackGroundImage.sprite = DataBase.Instance.CardViewSupportUnCommon;
                        }
                        else
                        {
                            BackGroundImage.sprite = DataBase.Instance.CardViewVesselUnCommon;
                        }
                    }
                    else
                    {
                        if (Card.KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support) != null)
                        {
                            BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewSupportUnCommon;
                        }
                        else
                        {
                            BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewVesselUnCommon;
                        }
                    }                      
                }
            break;

            case 2 :
                if (Card.IsSpell)
                {
                    if (IsUI)
                    {
                        BackGroundImage.sprite = DataBase.Instance.CardViewSpellRare;
                    }
                    else
                    {
                        BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewSpellRare;
                    }
                }
                else
                {
                    if (IsUI)
                    {
                        if (Card.KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support) != null)
                        {
                            BackGroundImage.sprite = DataBase.Instance.CardViewSupportRare;
                        }
                        else
                        {
                            BackGroundImage.sprite = DataBase.Instance.CardViewVesselRare;
                        }
                    }
                    else
                    {
                        if (Card.KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support) != null)
                        {
                            BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewSupportRare;
                        }
                        else
                        {
                            BackGroundSpriteRenderer.sprite = DataBase.Instance.CardViewVesselRare;
                        }
                    }                       
                }
            break;

            default:
            break;
        }            

        if (!IsChoiceCard && !IsScryCard && !IsReward)
        {
            Card.RefCardView = this;
        }

        Title.text = Card.Title;
        name = Title.text;
        Description.text = Card.Description;
        UpdateCost();

        if (IsUI)
        {
            ImageUI.sprite = Card.SpriteImage;
            ImageUI.SetNativeSize();
            if (!Card.IsSpell)
            {
                UpdateHollowVisual();
            }
        }
        else
        {
            ImageSpriteRenderer.sprite = Card.SpriteImage;
        }

        if (!Card.IsSpell)
        {
            // On cache les Text param inutiles
            bool HasPower = true;
            Life.gameObject.SetActive(true);

            var SupportKeyword = Card.KeyWords.FirstOrDefault(k => k.keyWordType == KeyWordType.support);
            if (SupportKeyword != null)
            {
                HasPower = false;
            }
            /*foreach (Effect effect in Card.Effects)
            {
                if (ContainsPowerBasedDamage(effect))
                {
                    HasPower = true;
                    break;
                }
            }*/
            if (HasPower)
            {
                Power.gameObject.SetActive(true);
            }
            else
            {
                Power.gameObject.SetActive(false);
            }

            UpdatePower();
            UpdateMaxLife();
            UpdateHollowVisual();
        }
        else
        {
            Life.gameObject.SetActive(false);
            Power.gameObject.SetActive(false);
        }

        if (AudioManager.Instance.IsValid(card.CardSelectedSound)) CardSelectedSound = card.CardSelectedSound;
        if (AudioManager.Instance.IsValid(card.CardUnSelectedSound)) CardUnSelectedSound = card.CardUnSelectedSound;
    }
    
    // Utilisé pour afficher une carte enemy pour la bulle d'info
    public void SetupEnemy(EnemyPermanentData data)
    {
        if (TryGetComponent<SortingGroup>(out var sr))
        {
            OriginalSortingOrder = sr.sortingOrder;
        }

        Title.text = data.Title;
        name = Title.text;
        Description.text = data.Description;

        if (IsUI)
        {
            ImageUI.sprite = data.SpriteImage;
            ImageUI.SetNativeSize();
        }
        else
        {
            ImageSpriteRenderer.sprite = data.SpriteImage;
        }

        // On cache les Text param inutiles
        bool HasPower = false;
        Life.gameObject.SetActive(true);
        cost.gameObject.SetActive(false);
        foreach (Effect effect in data.PossibleIntent)
        {
            if (ContainsPowerBasedDamage(effect))
            {
                HasPower = true;
                break;
            }
        }

        if (HasPower)
        {
            Power.gameObject.SetActive(true);
            Power.text = Mathf.Max(0, data.Power).ToString();
        }
        else
        {
            Power.gameObject.SetActive(false);
        }

        Life.text = Mathf.Max(0, data.Life).ToString();
        
        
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
            CombatSystem.Instance.PassivesChanged += UpdateCost;
        }
    }

    private void OnDisable()
    {
        if (CombatSystem.Instance != null)
        {
            CombatSystem.Instance.PassivesChanged -= UpdatePower;
            CombatSystem.Instance.PassivesChanged -= UpdateMaxLife;
            CombatSystem.Instance.PassivesChanged -= UpdateCost;
        }
    }

    private void UpdateCost()
    {
        if (Card == null) return;
        int TotalCost = Card.cost + Card.CalculateBonusCost();
        CurrentCost = TotalCost;
        UpdateCostText();
    }

    private void UpdatePower()
    {
        if (Card == null) return;
        int TotalPower = Card.Power + Card.CalculateBonusPower(Card, null);
        CurrentPower = TotalPower;
        UpdatePowerText();
    }

    private void UpdateMaxLife()
    {
        if (Card == null) return;
        int TotalLife = Card.Life + Card.CalculateBonusMaxLife(Card, null);
        CurrentLife = TotalLife;
        UpdateLifeText();
    }

    public void UpdateCostText()
    {
        cost.text = Mathf.Max(0, CurrentCost).ToString();
    }

    public void UpdateLifeText()
    {
        Life.text = Mathf.Max(0, CurrentLife).ToString();
    }

    public void UpdatePowerText()
    {
        Power.text = Mathf.Max(0, CurrentPower).ToString();
    }

    // UI HOVER SYSTEM
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!IsUI || IsInfoCard) return;
        Wrapper.transform.DOKill(); 
        Wrapper.transform.DOScale(Vector3.one * hoverScale, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!IsUI || IsInfoCard) return;
        Wrapper.transform.DOKill();
        Wrapper.transform.DOScale(Vector3.one, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
    }

    // Traitement des manipulations de carte sur l'UI
    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!IsReward && !IsInfoCard && !IsDeckViewCard)
        {
            if (IsChoiceCard && !IsInvalidChoice)
            {
                if (EffectHolder != null)
                {
                    CardSystem.Instance.EffectChoosed = EffectHolder;
                }
                else
                {
                    ZZZ_EmptyEffect DoNothingEffect = new ZZZ_EmptyEffect();
                    CardSystem.Instance.EffectChoosed = DoNothingEffect;
                }
            }
            else
            {
                if (!IsScryCard)
                {
                    if (ActionSystem.Instance.IsPerforming) return;
                    if (!CombatSystem.Instance.Interactable) return;
                }
                isDragging = true;
                Wrapper.transform.DOKill();
                Wrapper.transform.DOLocalMove(Vector3.zero, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
                Wrapper.transform.DOLocalRotate(Vector3.zero, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);          
                Wrapper.SetActive(true);                  
            }
        }
        else if (IsReward)
        {
            if (IsShopCard)
            {
                if (ShopSlotSystem.Instance.ShopInterractable)
                {
                    StartCoroutine(ShopSlotSystem.Instance.BuyCard(Card,this));
                }
            }
            else
            {
                if (IsRemoveReward)
                {
                    RewardSystem.Instance.PickCardFromRewardPanel(this,null,true);
                }
                else
                {
                    RewardSystem.Instance.PickCardFromRewardPanel(this);
                }
            }
        }
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (isDragging && IsUI)
        {
            if (IsScryCard || IsReward)
            {
                StartCoroutine(ManageMouseUp());
            }
        }
    }

    // Traitement des manipulations de carte en jeu
    void OnMouseEnter()
    {
        if (!IsReward)
        {
            if (!TargetSystem.Instance.CardTargetingActive)
            {
                if (ActionSystem.Instance.IsPerforming) return;
                if (!CombatSystem.Instance.Interactable) return;
            }
            if (isDragging) return;
            if (TryGetComponent<SortingGroup>(out var sr))
            {
                sr.sortingOrder = 10;
            }
            Wrapper.transform.DOKill(); 
            Wrapper.transform.DOScale(Vector3.one * hoverScale, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
            Wrapper.transform.DOLocalMove(new Vector3(0, 7, 0f), HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
            Wrapper.transform.DOLocalRotate(new Vector3(-5,0,-transform.eulerAngles.z), HoverScaleAnimationSpeed).SetEase(Ease.OutBack);

            if (!AudioManager.Instance.IsValid(Card.HoverCardSound))
            {
                RuntimeManager.PlayOneShot(AudioManager.Instance.HoverCardSound);
            }
            else
            {
                RuntimeManager.PlayOneShot(Card.HoverCardSound);
            }
        }
    }

    void OnMouseExit()
    {
        if (!IsReward)
        {
            if (isDragging) return;
            Wrapper.transform.DOKill(); 
            Wrapper.transform.DOScale(Vector3.one, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
            Wrapper.transform.DOLocalMove(Vector3.zero, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
            Wrapper.transform.DOLocalRotate(Vector3.zero, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);          
            if (TryGetComponent<SortingGroup>(out var sr))
            {
                sr.sortingOrder = OriginalSortingOrder;
            }
        }
    }

    void OnMouseDown()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (!IsReward)
        {
            if (ActionSystem.Instance.IsPerforming) return;
            if (!CombatSystem.Instance.Interactable) return;
            isDragging = true;
            Wrapper.transform.DOKill();
            Wrapper.transform.DOLocalMove(Vector3.zero, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
            Wrapper.transform.DOLocalRotate(new Vector3(-5,0,-transform.eulerAngles.z), HoverScaleAnimationSpeed).SetEase(Ease.OutBack);                          
        }
    }

    void OnMouseUp()
    {
        if (!Input.GetMouseButtonUp(0)) return;
        if (isDragging)
        {
            StartCoroutine(ManageMouseUp());
        }
    }

    public IEnumerator ManageMouseUp()
    {
        if (Card.PayX)
        {
            bool EffectCanceled = false;
            yield return StartCoroutine(CardSystem.Instance.ManagePayX(false, (result) =>
            {
                EffectCanceled = result;
            },null,this));

            if (EffectCanceled)
            {
                returnCardToHand();
                yield break;
            }
        }
        if (IsScryCard)
        {
            // Récupérer le canvas de l'UI
            Canvas canvas = GetComponentInParent<Canvas>();
            GraphicRaycaster gr = canvas.GetComponent<GraphicRaycaster>();
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };

            List<RaycastResult> results = new List<RaycastResult>();
            gr.Raycast(pointerData, results);

            bool hitDropDeckLayer = false;
            bool hitDropDiscardLayer = false;

            foreach (var result in results)
            {
                // Vérifie par layer ou tag
                if (((1 << result.gameObject.layer) & DropDeckLayer) != 0)
                {
                    hitDropDeckLayer = true;
                }
                else if (((1 << result.gameObject.layer) & DropDiscardLayer) != 0)
                {
                    hitDropDiscardLayer = true;
                }
            }

            if (hitDropDeckLayer)
            {
                isDragging = false;
                CardSystem.Instance.ScryCardViews.Remove(this);
                CardSystem.Instance.drawPile.PutTop(new[] { Card });
                DOTween.Kill(gameObject);
                Destroy(gameObject);
            }
            else if (hitDropDiscardLayer)
            {
                isDragging = false;
                CardSystem.Instance.ScryCardViews.Remove(this);
                CardSystem.Instance.discardPile.PutTop(new[] { Card });
                DOTween.Kill(gameObject);
                Destroy(gameObject);
            }
            else
            {
                isDragging = false;
                yield break;
            }
        }
        else
        {
            if (ManaSystem.Instance.HasEnoughMana(Mathf.Max(0, CurrentCost)))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit[] hits = Physics.RaycastAll(ray, 15f, DropAreaLayer);

                bool hitDropArea = false;

                foreach (var hit in hits)
                {
                    if (hit.collider != null)
                    {
                        hitDropArea = true;
                    }
                }

                if (Card.IsSpell)
                {
                    if (hitDropArea)
                    {
                        foreach (var effect in Card.Effects)
                        {
                            if (effect?.EffectTargetLimitations != null && effect.EffectTargetLimitations.Count > 0)
                            {
                                if (effect.MultiHit < 1) effect.MultiHit = 1;
                                if (!TargetSystem.Instance.limitationHasEnoughtTarget(effect.EffectTargetLimitations, effect.EffectTargetNumber, effect.MultiHit))
                                {
                                    returnCardToHand(true);
                                    yield break;
                                }
                            }
                        }

                        isDragging = false;   
                        PlayCardGA playCardGA = new(this);
                        playCardGA.CardActionner = Card;
                        ActionSystem.Instance.Perform(playCardGA);

                        CounterTypeInfo counterTypeInfo = new CounterTypeInfo(false, false, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.SpellCast);
                        CounterSystem.Instance.Add(counterTypeInfo);
                        counterTypeInfo = new CounterTypeInfo(true, false, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.SpellCast);
                        CounterSystem.Instance.Add(counterTypeInfo);

                        counterTypeInfo = new CounterTypeInfo(true, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.SpellCast);
                        CounterSystem.Instance.Add(counterTypeInfo);
                        counterTypeInfo = new CounterTypeInfo(false, true, Enemy_Player_ENUM.Player,KeyWordType.NULL,CounterType.SpellCast);
                        CounterSystem.Instance.Add(counterTypeInfo);
                    }
                    else
                    {
                        returnCardToHand();
                    }
                }
                else
                {
                    if (hitDropArea)
                    {
                        GameObject Parent = null;
                        if (SlotSystem.Instance.GetFreeSlot(Enemy_Player_ENUM.Player) == null)
                        {
                            // LimitReached
                            returnCardToHand(true);
                        }
                        else
                        {
                            Parent = slotView.gameObject;                       
                            if (Parent != null)
                            {
                                foreach (var effect in Card.Effects)
                                {
                                    if (effect?.EffectTargetLimitations != null && effect.EffectTargetLimitations.Count > 0)
                                    {
                                        if (effect.MultiHit < 1) effect.MultiHit = 1;
                                        if (!TargetSystem.Instance.limitationHasEnoughtTarget(effect.EffectTargetLimitations, effect.EffectTargetNumber, effect.MultiHit))
                                        {
                                            returnCardToHand(true);
                                            yield break;
                                        }
                                    }
                                }

                                if (GhostView != null)
                                {
                                    //EnemySystem.Instance.RemoveVisualTargeting();
                                    CombatSystem.Instance.Player_Permanents.Remove(GhostView);
                                    Destroy(GhostView.gameObject);
                                    slotView = null;
                                }

                                isDragging = false;
                                SummonGA summonGA = new(Card);
                                ActionSystem.Instance.Perform(summonGA);
                                CounterTypeInfo counterTypeInfo = new CounterTypeInfo(true, false, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.PermanentCast);
                                CounterSystem.Instance.Add(counterTypeInfo);
                                counterTypeInfo = new CounterTypeInfo(true, false, Enemy_Player_ENUM.Player,KeyWordType.NULL,CounterType.PermanentCast);
                                CounterSystem.Instance.Add(counterTypeInfo);

                                counterTypeInfo = new CounterTypeInfo(true, true, Enemy_Player_ENUM.Player, KeyWordType.NULL, CounterType.PermanentCast);
                                CounterSystem.Instance.Add(counterTypeInfo);
                                counterTypeInfo = new CounterTypeInfo(true, true, Enemy_Player_ENUM.Player,KeyWordType.NULL,CounterType.PermanentCast);
                                CounterSystem.Instance.Add(counterTypeInfo);
                            }                            
                        }
                    }
                    else
                    {
                        returnCardToHand();
                    }
                }
            }
            else
            {
                returnCardToHand(true);
            }
        }

        yield return null;
    }

    public void returnCardToHand(bool ErrorSound = false)
    {
        if (GhostView != null)
        {
            EnemySystem.Instance.RemoveVisualTargeting();
            CombatSystem.Instance.Player_Permanents.Remove(GhostView);
            Destroy(GhostView.gameObject);
            slotView = null;
        }
        isDragging = false;
        HandView handView = HandView.Instance;
        transform.DOKill();
        handView.UpdateCardPos(0.15f);
        Wrapper.transform.DOKill(); 
        Wrapper.transform.DOScale(Vector3.one, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
        Wrapper.transform.DOLocalMove(Vector3.zero, HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
        Wrapper.transform.DOLocalRotate(new Vector3(0, 0, 0), HoverScaleAnimationSpeed).SetEase(Ease.OutBack);
        if (TryGetComponent<SortingGroup>(out var sr))
        {
            sr.sortingOrder = OriginalSortingOrder;
        }
        if (ErrorSound)
        {
            if (!AudioManager.Instance.IsValid(Card.CannotPlayCardSound))
            {
                RuntimeManager.PlayOneShot(AudioManager.Instance.CannotPlayCardSound);
            }
            else
            {
                RuntimeManager.PlayOneShot(Card.CannotPlayCardSound);
            }            
        }
    }

    void Update()
    {
        if (isDragging && !WhaitForPayX)
        {
            if (IsScryCard)
            {
                RectTransform rect = (RectTransform)transform;
                Canvas canvas = GetComponentInParent<Canvas>();

                RectTransform parentRect = rect.parent as RectTransform;

                Vector2 pos;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentRect,
                    Input.mousePosition,
                    canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                    out pos
                );

                rect.DOKill();
                rect.DOAnchorPos(pos, 0.25f).SetEase(Ease.OutCubic);
            }
            else
            {
                Vector3 mousePos = GetMouseWorldPositionOnZ(0);
                DOTween.Kill(gameObject);
                transform.DOMove(mousePos, 0.25f).SetEase(Ease.OutCubic);
                transform.DORotate(Vector3.zero, 0.25f);
                if (!Card.IsSpell)
                {
                    //Instanciate fantome
                    if (slotView == null)
                    {
                        slotView = SlotSystem.Instance.GetFreeSlot(Enemy_Player_ENUM.Player);
                        if (slotView != null)
                        {
                            GhostView = PermanentViewCreator.Instance.CreatePermanentViewCreator(Card, false, slotView, true);
                            SpriteRenderer renderer = GhostView.GetComponentInChildren<SpriteRenderer>();

                            CombatSystem.Instance.Player_Permanents.Add(GhostView);

                            if (renderer != null)
                            {
                                Color color = renderer.color;
                                color.a = 0.3f;
                                renderer.color = color;
                            }
                            
                            Debug.Log(" ------------------Ghost REMAP--------------------");
                            EnemySystem.Instance.RemapTarget(false, true, GhostView);         
                        }
                    }
                }
            }           
        }
    }

    public static Vector3 GetMouseWorldPositionOnZ(float z)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        Plane plane = new Plane(Vector3.forward, new Vector3(0, 0, z));

        if (plane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }

        return Vector3.zero;
    }

    public void UpdateHollowVisual()
    {         
        if (Card.Durability <= 0)
        {
            CardUniVisualEffect.SetHollow(0.1f);
        }
        else
        {
            CardUniVisualEffect.SetHollow(0f);         
        }            
    }

    public void UpdateHandAuraVisual(bool Reset = false)
    {         
        if (Reset)
        {
            CardUniVisualEffect.SetHandBorder(0f);  
            return;
        }

        if (ManaSystem.Instance.currentMana >= CurrentCost)
        {
            CardUniVisualEffect.SetHandBorder(1f);
        }
        else
        {
            CardUniVisualEffect.SetHandBorder(0f);         
        }            
    }

    public void ActiveSelectEffect()
    {
        CardUniVisualEffect.SetSelected(1f);
        RuntimeManager.PlayOneShot(CardSelectedSound);  
    }

    public void RemoveSelectEffect(bool SoundUp)
    {
        CardUniVisualEffect.SetSelected(0f);
        if (SoundUp)
        {
            RuntimeManager.PlayOneShot(CardUnSelectedSound);
        }
    }

    public void UnvalidChoiceCard()
    {
        IsInvalidChoice = true;
        if (IsUI)
        {
            Color c = BackGroundImage.color;
            c.a = 0.3f;
            BackGroundImage.color = c;
        }
        else
        {
            Color c = BackGroundSpriteRenderer.color;
            c.a = 0.3f;
            BackGroundSpriteRenderer.color = c;
        }
    }
}
