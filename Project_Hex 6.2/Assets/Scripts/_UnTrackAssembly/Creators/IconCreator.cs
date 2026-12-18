using DG.Tweening;
using UnityEngine;

public class IconCreator : Singleton<IconCreator>
{
    [SerializeField] private GameObject IconPrefab;

    [field: Header("Properties")]
    [SerializeField] private Sprite DeathTriggerSprite;
    [SerializeField] private Sprite SacTriggerSprite;
    [SerializeField] private Sprite OnSelfDamagedTriggerSprite;
    [SerializeField] private Sprite WardBreakSprite;
    [SerializeField] private Sprite Inert1Sprite;
    [SerializeField] private Sprite Inert2Sprite;
    [SerializeField] private Sprite Inert3Sprite;
    [SerializeField] private Sprite Inert4Sprite;
    [SerializeField] private Sprite Inert5Sprite;
    [SerializeField] private Sprite InertSprite;
    [SerializeField] public Sprite HealSelfSprite;
    [SerializeField] public Sprite DynamicTargetingSprite;
    [SerializeField] public Sprite BanishOnKillSprite;
    [SerializeField] public Sprite Charging1Sprite;
    [SerializeField] public Sprite Charging2Sprite;
    [SerializeField] public Sprite Charging3Sprite;
    [SerializeField] public Sprite Charging4Sprite;
    [SerializeField] public Sprite Charging5Sprite;
    [SerializeField] public Sprite WardingSprite;
    [SerializeField] public Sprite DecaySprite1;
    [SerializeField] public Sprite DecaySprite2;
    [SerializeField] public Sprite DecaySprite3;
    [SerializeField] public Sprite DecaySprite4;
    [SerializeField] public Sprite DecaySprite5;
    [SerializeField] public Sprite TaxSprite;
    [SerializeField] public Sprite PingSprite;
    [SerializeField] public Sprite Ripost2Sprite;
    [SerializeField] public Sprite Ripost3Sprite;
    [SerializeField] public Sprite RipostInfSprite;
    [SerializeField] public Sprite RipostStaticSprite;
    [SerializeField] public Sprite ScalingSprite;
    [SerializeField] public Sprite ThornsSprite;
    [SerializeField] public Sprite RangedSprite;
    [SerializeField] public Sprite Buffed1Sprite;
    [SerializeField] public Sprite Buffed2Sprite;
    [SerializeField] public Sprite Buffed3Sprite;
    [SerializeField] public Sprite Debuffed1Sprite;
    [SerializeField] public Sprite Debuffed2Sprite;
    [SerializeField] public Sprite Debuffed3Sprite;


    [field: Header("Intent")]
    [SerializeField] public Sprite DamageMonoSprite;
    [SerializeField] public Sprite DamageMultiSprite;
    [SerializeField] public Sprite DamageAOESprite;
    [SerializeField] public Sprite LifeLossSprite;
    [SerializeField] public Sprite HealOtherSprite;
    [SerializeField] public Sprite BuffSprite;
    [SerializeField] public Sprite DebuffSprite;
    [SerializeField] public Sprite WardSprite;
    [SerializeField] public Sprite InvocSprite;
    [SerializeField] public Sprite InvocCurseSprite;
    [SerializeField] public Sprite DiscardSprite;

    public GameObject CreateIconIntent(Sprite Image, Transform Parent = null)
    {
        GameObject Icon = Instantiate(IconPrefab, Parent);
        SpriteRenderer SP = Icon.GetComponent<SpriteRenderer>();
        SP.sprite = Image;
        return Icon;
    }

    public GameObject CreateIcon(int value, string IconeType, Transform Parent = null)
    {
        GameObject Icon = Instantiate(IconPrefab, Parent);
        SpriteRenderer SP = Icon.GetComponent<SpriteRenderer>();

        switch (IconeType)
        {
            // Properties
            case "DeathTrigger":
                SP.sprite = DeathTriggerSprite;
                break;

            case "SacTrigger":
                SP.sprite = SacTriggerSprite;
                break;

            case "OnSelfDamageTrigger":
                SP.sprite = OnSelfDamagedTriggerSprite;
                break;

            case "WardBreak":
                SP.sprite = WardBreakSprite;
                break;

            case "Inert1": // ?
                SP.sprite = Inert1Sprite;
                break;

            case "Inert2": // ?
                SP.sprite = Inert2Sprite;
                break;

            case "Inert3": // ?
                SP.sprite = Inert3Sprite;
                break;

            case "Inert4": // ?
                SP.sprite = Inert4Sprite;
                break;

            case "Inert5":  // ?
                SP.sprite = Inert5Sprite;
                break;

            case "Inert": // ?
                SP.sprite = InertSprite;
                break;

            case "HealSelf":
                SP.sprite = HealSelfSprite;
                break;

            case "DynamicTargeting":
                SP.sprite = DynamicTargetingSprite;
                break;

            case "BanishOnKill": // ?
                SP.sprite = BanishOnKillSprite;
                break;

            case "Charging1": // ?
                SP.sprite = Charging1Sprite;
                break;

            case "Charging2": // ?
                SP.sprite = Charging2Sprite;
                break;

            case "Charging3": // ?
                SP.sprite = Charging3Sprite;
                break;

            case "Charging4": // ?
                SP.sprite = Charging4Sprite;
                break;

            case "Charging5": // ?
                SP.sprite = Charging5Sprite;
                break;

            case "Warding":
                SP.sprite = WardingSprite;
                break;

            case "Decay":
                if (value == 1)
                {
                    SP.sprite = DecaySprite1;
                }
                else if (value == 2)
                {
                    SP.sprite = DecaySprite2;
                }
                else if (value == 3)
                {
                    SP.sprite = DecaySprite3;
                }           
                else if (value == 4)
                {
                    SP.sprite = DecaySprite4;
                }
                else if (value == 5)
                {
                    SP.sprite = DecaySprite5;
                }
                break;

            case "Tax":
                SP.sprite = TaxSprite;
                break;

            case "Ping":
                SP.sprite = PingSprite;
                break;

            case "Discard":
                SP.sprite = DiscardSprite;
                break;

            case "Ripost":
                if (value == 0)
                {
                    SP.sprite = RipostStaticSprite;
                }
                else if (value == 2)
                {
                    SP.sprite = Ripost2Sprite;
                }
                else if (value == 3)
                {
                    SP.sprite = Ripost3Sprite;
                }           
                else if (value == 99)
                {
                    SP.sprite = RipostInfSprite;
                }
                break;
            case "Scaling":
                SP.sprite = ScalingSprite;
                break;

            case "Thorns":
                SP.sprite = ThornsSprite;
                break;

            case "Ranged":
                SP.sprite = RangedSprite;
                break;

            case "Buffed1": // ?
                SP.sprite = Buffed1Sprite;
                break;

            case "Buffed2": // ?
                SP.sprite = Buffed2Sprite;
                break;

            case "Buffed3": // ?
                SP.sprite = Buffed3Sprite;
                break;

            case "Debuffed1": // ?
                SP.sprite = Debuffed1Sprite;
                break;

            case "Debuffed2": // ?
                SP.sprite = Debuffed2Sprite;
                break;

            case "Debuffed3": // ?
                SP.sprite = Debuffed3Sprite;
                break;

            // Intent
            case "DamageMono":
                SP.sprite = DamageMonoSprite;
                break;

            case "DamageMulti":
                SP.sprite = DamageMultiSprite;
                break;

            case "DamageAOE":
                SP.sprite = DamageAOESprite;
                break;

            case "LifeLoss":
                SP.sprite = LifeLossSprite;
                break;

            case "HealOther":
                SP.sprite = HealOtherSprite;
                break;

            case "Buff":
                SP.sprite = BuffSprite;
                break;

            case "Debuff":
                SP.sprite = DebuffSprite;
                break;

            case "Ward":
                SP.sprite = WardSprite;
                break;

            case "Invoc":
                SP.sprite = InvocSprite;
                break;

            case "InvocCurse":
                SP.sprite = InvocCurseSprite;
                break;

            default:
                Debug.LogWarning($"Unknown icon type: {IconeType}");
                break;
        }

        return Icon;
    }

}
