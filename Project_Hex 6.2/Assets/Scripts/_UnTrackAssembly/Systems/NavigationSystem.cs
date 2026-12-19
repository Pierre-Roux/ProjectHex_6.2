using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;

public class NavigationSystem : Singleton<NavigationSystem>
{
    [SerializeField] public GameObject NavPanel;
    [SerializeField] public GameObject NavPanelContent;
    [SerializeField] public GameObject EventSLideParent;
    [SerializeField] public GameObject EndGameDefeatPanel;
    [SerializeField] public GameObject HidePanelDefeatBtn;
    [SerializeField] public TMP_Text CardCounterText;
    [SerializeField] public TMP_Text StageTitleText;
    [SerializeField] public TMP_Text NavLevelText;

    [HideInInspector] public List<NavCardData> NavDeckData;
    [HideInInspector] private DataBase dataBase;
    [HideInInspector] public int NavOptionNumber;
    [HideInInspector] public int CardCounter;
    [HideInInspector] public List<NavCardData> NavCardChoice;

    [HideInInspector] public bool Interractable;
    [HideInInspector] public bool RedrawStarted;


    private void Start()
    {
        Interractable = false;
        RedrawStarted = false;
        dataBase = DataBase.Instance;
        NavDeckData = dataBase.NavDeckList;
        foreach (NavCardData item in dataBase.TemporaryNavDeckList)
        {
            NavDeckData.Add(item);
        }
        foreach (NavCardData item in dataBase.TemporaryNavDeckListToRemove)
        {
            NavDeckData.Remove(item);
        }
        dataBase.TemporaryNavDeckList.Clear();
        dataBase.TemporaryNavDeckListToRemove.Clear();

        CardCounter = NavDeckData.Count;

        UpdateCardCounterText();
        UpdateStageTitleText();
        UpdateNavLevelText();

        //DataBase.Instance.CurrentStageTier = CombatSystem.Instance.CurrentStageTier + 1;
        NavOptionNumber = dataBase.NavOptionNumber;
        NavDeckData.Shuffle();
        StartCoroutine(DrawNavigation());
    }

    public void UpdateCardCounterText()
    {
        CardCounterText.text = CardCounter.ToString();
    }

    public void UpdateStageTitleText()
    {
        StageTitleText.text = dataBase.CurrentStage.name;
    }

    public void UpdateNavLevelText()
    {
        NavLevelText.text = dataBase.NBNavTurn.ToString();
    }

    public IEnumerator DrawNavigation()
    {
        NavCardChoice.Clear();
        NavCardChoice = new List<NavCardData>();

        dataBase.NBNavTurn++;

        if (NavDeckData.Count == 0)
        {
            StartCoroutine(HandleBossFight());
            yield break;
        }

        for (int i = 0; i < NavOptionNumber; i++)
        {
            NavCardData NavCard = NavDeckData.Draw();
            if (NavCard != null)
            {
                NavCardChoice.Add(NavCard);
            }
        }

        for (int i = 0; i < NavCardChoice.Count; i++)
        {
            NavCardViewCreator.Instance.CreateNavCardView(NavCardChoice[i], Vector3.zero, Quaternion.identity, NavPanelContent.transform);
            CardCounter--;
            UpdateCardCounterText();
            yield return new WaitForSeconds(0.2f);
        }

        UpdateNavLevelText();

        yield return null;
        Interractable = true;
        RedrawStarted = false;
    }

    public void Redraw()
    {
        RedrawStarted = true;
        StartCoroutine(RedrawNavigation());
    }

    public IEnumerator RedrawNavigation()
    {
        Interractable = false;
        yield return StartCoroutine(ClearNavigation());
        StartCoroutine(DrawNavigation());
    }

    public IEnumerator ClearNavigation()
    {
        Interractable = false;
        List<Transform> children = new List<Transform>();

        for (int i = 0; i < NavPanelContent.transform.childCount; i++)
        {
            children.Add(NavPanelContent.transform.GetChild(i));
        }

        foreach (Transform child in children)
        {
            if (child.gameObject != null)
            {
                Destroy(child.gameObject);
                yield return new WaitForSeconds(0.2f);
            }
        }

        yield break;
    }

    public IEnumerator HandleFight(GameObject Enemy = null, List<GameObject> Pool = null)
    {
        Interractable = false;
        yield return null;
        if (Enemy != null)
        {
            dataBase.NavDeckList = NavDeckData;
            dataBase.SelectedEnemy = Enemy;
            yield return null;
            SceneManager.LoadScene("CombatScene");            
        }
        else if (Pool != null)
        {
            if (Pool.Count > 0)
            {
                dataBase.NavDeckList = NavDeckData;
                int RDMIndex = Random.Range(0,Pool.Count);
                dataBase.SelectedEnemy = Pool[RDMIndex];
                yield return null;
                SceneManager.LoadScene("CombatScene");
            }             
        }
        else
        {
            List<GameObject> EnemyPool = dataBase.NBNavTurn <= 3 ? dataBase.CurrentStage.EnemiesTier1
                : dataBase.NBNavTurn <= 6 ? dataBase.CurrentStage.EnemiesTier2
                : dataBase.CurrentStage.EnemiesTier3;
            if (EnemyPool.Count > 0)
            {
                dataBase.NavDeckList = NavDeckData;
                int RDMIndex = Random.Range(0,EnemyPool.Count);
                dataBase.SelectedEnemy = EnemyPool[RDMIndex];
                yield return null;
                SceneManager.LoadScene("CombatScene");
            }            
        }
    }

    public IEnumerator HandleEliteFight()
    {
        Interractable = false;
        yield return null;
        List<GameObject> EnemyPool = dataBase.NBNavTurn <= 3 ? dataBase.CurrentStage.Elite_EnemiesTier1
            : dataBase.NBNavTurn <= 6 ? dataBase.CurrentStage.Elite_EnemiesTier2
            : dataBase.CurrentStage.Elite_EnemiesTier3;
        if (EnemyPool.Count > 0)
        {
            dataBase.NavDeckList = NavDeckData;
            int RDMIndex = Random.Range(0,EnemyPool.Count-1);
            dataBase.SelectedEnemy = EnemyPool[RDMIndex];
            yield return null;
            SceneManager.LoadScene("CombatScene");
        }
    }


    public IEnumerator HandleBossFight()
    {
        Interractable = false;
        yield return null;
        List<GameObject> EnemyPool = dataBase.CurrentStage.Boss_Enemies;
        if (EnemyPool.Count > 0)
        {
            dataBase.NavDeckList = NavDeckData;
            int RDMIndex = Random.Range(0,dataBase.CurrentStage.Boss_Enemies.Count-1);
            dataBase.SelectedEnemy = EnemyPool[RDMIndex];
            dataBase.BossFight = true;

            yield return null;
            SceneManager.LoadScene("CombatScene");
        }
    }

    public IEnumerator HandleShop()
    {
        Interractable = false;
        dataBase.NavDeckList = NavDeckData;
        yield return null;
        SceneManager.LoadScene("ShopScene");
    }

    public IEnumerator HandleEvent(NavCardData EventData)
    {
        Interractable = false;
        Instantiate(EventData.EventObject, EventSLideParent.transform.position, Quaternion.identity, EventSLideParent.transform);
        yield return null;
    }
}
