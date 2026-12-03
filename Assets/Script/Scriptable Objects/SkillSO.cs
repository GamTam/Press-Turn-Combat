using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillSO", menuName = "Scriptable Objects/SkillSO")]
public class SkillSO : ScriptableObject
{
    public string Name;
    public int CostAmount;
    public bool CostsHP;
    public int BaseDamage;
    
    [Space]
    public bool UseMagForDamageCalc;
    public DamageTypes ElementType;
    public bool Multihit;

    [Space]
    public bool Healing;
    public BuffType BuffType;
    public BuffStats BuffStats;
    public int HowManyBuffTiers;
    
    [Space]
    public StatusEffectType StatusEffect;
    public int StatusEffectChance;
    public bool PhysCharge;
    public bool MagCharge;
    
    [Space]
    public List<PressTurn> PressTurnsToAdd;
}
