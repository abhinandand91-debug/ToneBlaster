using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DamageProfile", menuName = "ToneBlaster/Combat/Damage Profile")]
public class DamageProfile : ScriptableObject
{
    public float impactRadius = 2.5f;
    public float maxDamage = 100f;
    public float minDamage = 20f;
}