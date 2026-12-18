using System.Collections.Generic;
using FMODUnity;
using SerializeReferenceEditor;
using UnityEngine;

[CreateAssetMenu(menuName = ("Data/EnemyPermanent"))]
public class EnemyPermanentData : ScriptableObject
{
    [field: Header("Mandatory")]
    [field: SerializeField] public string Title;
    [field: SerializeField] public string Description;
    [field: SerializeField] public Sprite PermanentImage;
    [field: SerializeField] public Sprite SpriteImage;
    [field: SerializeField] public Sprite IntentConstructImage;
    [field: SerializeField] public int Life;
    [field: SerializeField] public int Power;
    [field: SerializeField] public int Armor;
    [field: SerializeField] public int NbRiposte = 1;
    [field: SerializeField] public bool IsCore;
    [field: SerializeReference, SR] public List<KeyWord> KeyWords = new();
    [field: SerializeField] public bool Banish { get; private set; }


    [field: Header("Effects")]
    [field: SerializeReference, SR] public List<Effect> PossibleIntent { get; private set; }

    [field: Header("Sequence")]
    [field: SerializeField] public bool RDMSequence;
    [field: SerializeField] public List<string> IntentSequence { get; private set; }
    [field: SerializeField] public bool LoopingSequence;

    [field: Header("Audio")]
    [field: SerializeField] public EventReference SummonEPermanentSound;
    [field: SerializeField] public EventReference DieSound;
    [field: SerializeField] public EventReference BeingDamageSound;
    [field: SerializeField] public EventReference BeingDamageOnArmorSound;
    [field: SerializeField] public EventReference ArmorBreakSound;
    [field: SerializeField] public EventReference CollateralSound;
    [field: SerializeField] public EventReference BeingHealSound;
    [field: SerializeField] public EventReference BeingArmorSound;
    [field: SerializeField] public EventReference BeingShieldSound;
    [field: SerializeField] public EventReference LoseShieldSound;
    [field: SerializeField] public EventReference GainPowerSound;
    [field: SerializeField] public EventReference LosePowerSound;
    [field: SerializeField] public EventReference TakeLifeLossSound;
    [field: SerializeField] public EventReference BuffLifeSound;
    [field: SerializeField] public EventReference DebuffLifeSound;
    [field: SerializeField] public EventReference ActivateSound;
    [field: SerializeField] public EventReference SelectedSound;
    [field: SerializeField] public EventReference UnSelectedSound;
}
