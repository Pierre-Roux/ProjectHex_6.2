using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NavEvent : MonoBehaviour
{
    [SerializeField] public GameObject NextSlide;
    [SerializeField] public GameObject NextSlide2;

    [SerializeField] public NavCardData NavCardReward;
    [SerializeField] public List<NavCardData> NavCardDraftPool;
    [SerializeField] public CardData CardReward;
    [SerializeField] public List<CardData> CardDraftPool;

    [SerializeField] public GameObject Enemy;
    [SerializeField] public GameObject Enemy1;
    [SerializeField] public List<GameObject> EnemyPool;


    [SerializeField] public bool AlsoGainLifeOnGainMax = true;
    [SerializeField] public bool PercentageofGainLife = false;

    private NavigationSystem navigationSystem;
    private DataBase dataBase;

    public void Start()
    {
        navigationSystem = NavigationSystem.Instance;
        dataBase = DataBase.Instance;

    }
    private bool exiting;

    public void OpenNextSlide(int slideIndex)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        Exit(() =>
        {
            switch (slideIndex)
            {
                case 0:
                    Instantiate(NextSlide, transform.position, Quaternion.identity, navigationSystem.EventSLideParent.transform);
                    break;
                case 1:
                    Instantiate(NextSlide2, transform.position, Quaternion.identity, navigationSystem.EventSLideParent.transform);
                    break;
                default:
                    Debug.Log("Slide non trouvé");
                    break;
            }

            Destroy(gameObject, 0.1f);
        });
    }

    public void GainLife(int Amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        bool died = false;
        int HealAmount;

        if (PercentageofGainLife)
        {
            HealAmount = Mathf.RoundToInt(dataBase.MaxCoreLife * Amount / 100);
        }
        else
        {
            HealAmount = Amount;
        }

        if (dataBase.CoreLife + HealAmount > 0)
        {
            if (dataBase.CoreLife  + HealAmount > dataBase.MaxCoreLife)
            {
                dataBase.CoreLife = dataBase.MaxCoreLife;
            }
            else
            {
                dataBase.CoreLife += HealAmount;
            }
        }
        else
        {
            died = true;
            navigationSystem.EndGameDefeatPanel.SetActive(true);
            navigationSystem.HidePanelDefeatBtn.SetActive(true);
            AudioManager.Instance.ChangeMusic(AudioManager.Instance.DefeatMusic);
        }

        Life_Manager life_Manager = Life_Manager.Instance;
        life_Manager.UpdateLifeTextText();

        closeSlide(!died);
    }

    public void GainMaxLife(int Amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        bool died = false;

        if (dataBase.MaxCoreLife + Amount > 0)
        {
            if (AlsoGainLifeOnGainMax)
            {
                dataBase.MaxCoreLife +=Amount;
                dataBase.CoreLife += Amount;
            }
            else
            {
                dataBase.MaxCoreLife +=Amount;
            }
        }
        else
        {
            died = true;
            navigationSystem.EndGameDefeatPanel.SetActive(true);
            navigationSystem.HidePanelDefeatBtn.SetActive(true);
            AudioManager.Instance.ChangeMusic(AudioManager.Instance.DefeatMusic);
        }

        Life_Manager life_Manager = Life_Manager.Instance;
        life_Manager.UpdateLifeTextText();

        closeSlide(!died);
    }
    
    public void Gain_Money(int Amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        Money_Manager money_Manager = Money_Manager.Instance;
        dataBase.Money += Amount;
        money_Manager.UpdateMoneyText();
        
        if (!navigationSystem.RedrawStarted)
        {
            closeSlide(true);
        }
    }

    public void DraftReward(int Amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        RewardSystem.Instance.OpenCardRewardPanel();
        RewardSystem.Instance.DraftReward(Amount);
    }

    public void DraftRewardFromPool(int Amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        RewardSystem.Instance.OpenCardRewardPanel();
        RewardSystem.Instance.DraftReward(Amount,CardDraftPool);
    }

    public void RemoveCardsFromDeck(int Amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        RewardSystem.Instance.OpenCardRewardPanel();
        RewardSystem.Instance.RemoveCards(Amount);
    }

    public void RemoveNavCardsFromDraw(int Amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        RewardSystem.Instance.OpenCardRewardPanel();
        RewardSystem.Instance.RemoveNavCards(Amount);
    }

    public void Gain_CardReward()
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        dataBase.DeckList.Add(CardReward);

        if (!navigationSystem.RedrawStarted)
        {
            closeSlide(true);
        }
    }

    public void Gain_NavCardReward()
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        navigationSystem.NavDeckData.Add(NavCardReward);
        navigationSystem.CardCounter++;
        navigationSystem.UpdateCardCounterText();

        if (!navigationSystem.RedrawStarted)
        {
            closeSlide(true);
        }
    }

    public void DraftNavCardRewardFromPool(int amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        RewardSystem.Instance.OpenCardRewardPanel();
        RewardSystem.Instance.DraftNavCard(amount,NavCardDraftPool);
    }

    public void StartFight(int amount)
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        NavigationSystem NavSys = NavigationSystem.Instance;
        if (amount == 0)
        {
            StartCoroutine(NavSys.HandleFight(Enemy));
        }
        else if (amount == 1)
        {
            StartCoroutine(NavSys.HandleFight(Enemy1));
        }
    }

    public void StartFightFromPool()
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        NavigationSystem NavSys = NavigationSystem.Instance;
        StartCoroutine(NavSys.HandleFight(null,EnemyPool));
    }

    public void OpenShop()
    {
        if (RewardSystem.Instance.WaitingForDraft) return;
        NavigationSystem NavSys = NavigationSystem.Instance;
        StartCoroutine(NavSys.HandleShop());
    }

    // Used by buttons in events
    public void CloseSLide()
    {
        if (!navigationSystem.RedrawStarted)
        {
            closeSlide(true);
        }
    }

    private void closeSlide(bool BecomeInteractable)
    {
        Exit(() =>
        {
            navigationSystem.Interractable = BecomeInteractable;

            navigationSystem.Redraw();

            Destroy(gameObject, 0.1f);
        });
    }

    private void Exit(Action exitAction)
    {
        if (exiting) return;
        exiting = true;
        StartCoroutine(ExitAfterDraft(exitAction));
    }

    private IEnumerator ExitAfterDraft(Action exitAction)
    {
        yield return null;
        yield return new WaitUntil(() => !RewardSystem.Instance.WaitingForDraft);
        exitAction();
    }
}
