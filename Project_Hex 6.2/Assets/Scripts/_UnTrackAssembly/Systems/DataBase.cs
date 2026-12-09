using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class DataBase : Singleton<DataBase>
{
    public CardPool ColorLessCardPool;
    public CardPool ChoosedCardPool;
    public CardPool BossCardPool;

    public List<Stage> Stages;

    public int Money;
    public int MaxMana;
    public int MaxHandCount;
    public int MaxPowerGrid;
    public int NBCardDrawAtStartTurn;
    public int NavOptionNumber;

    public int Common_Weigh;
    public int Uncommon_Weigh;
    public int Rare_Weigh;

    [HideInInspector] public PlayerData CurrentPlayer;
    [HideInInspector] public GameObject SelectedEnemy;

    [HideInInspector] public List<CardData> INITIALDeckList;
    [HideInInspector] public List<NavCardData> INITIALNavDeckList;
    [HideInInspector] public List<CardData> DeckList;
    [HideInInspector] public List<NavCardData> NavDeckList;
    [HideInInspector] public List<NavCardData> TemporaryNavDeckList;
    [HideInInspector] public List<NavCardData> TemporaryNavDeckListToRemove;

    [HideInInspector] public Stage CurrentStage;

    //AudioSource
    [HideInInspector] public StudioEventEmitter AudioSource;

    //Option
    [HideInInspector] public float MasterVolume;

    //For fight
    [HideInInspector] public int CoreLife;
    [HideInInspector] public int MaxCoreLife;
    [HideInInspector] public int BaseCoreLife;
    [HideInInspector] public bool BossFight;

    //CardSprites
    public Sprite CardViewVesselCommon;
    public Sprite CardViewVesselUnCommon;
    public Sprite CardViewVesselRare;

    public Sprite CardViewSupportCommon;
    public Sprite CardViewSupportUnCommon;
    public Sprite CardViewSupportRare;

    public Sprite CardViewSpellCommon;
    public Sprite CardViewSpellUnCommon;
    public Sprite CardViewSpellRare;

    public new void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);
        UpdateOptions();
    }

    public void UpdateOptions()
    {
        if(PlayerPrefs.HasKey("MasterVolume"))
        {
            MasterVolume = PlayerPrefs.GetFloat("MasterVolume");
            Bus masterBus = RuntimeManager.GetBus("bus:/");
            masterBus.setVolume(MasterVolume);            
        }
    }

    void Start()
{
    for (int i = 0; i < 2000; i++)
    {
        int RDMIndex = Random.Range(0, 2);
        Debug.Log(RDMIndex);
    }
}
}
