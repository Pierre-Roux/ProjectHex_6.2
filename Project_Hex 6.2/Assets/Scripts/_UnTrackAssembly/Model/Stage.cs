using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Stage")]
public class Stage : ScriptableObject
{
    [SerializeField] public string Name;
    [SerializeField] public int Tier;
    [SerializeField] public NavCardPool StageNavCardPool;
    [SerializeField] public List<GameObject> EnemiesTier1;
    [SerializeField] public List<GameObject> EnemiesTier2;
    [SerializeField] public List<GameObject> EnemiesTier3;
    [SerializeField] public List<GameObject> Elite_EnemiesTier1;
    [SerializeField] public List<GameObject> Elite_EnemiesTier2;
    [SerializeField] public List<GameObject> Elite_EnemiesTier3;
    [SerializeField] public List<GameObject> Boss_Enemies;
}
