using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ProjectileConfig", menuName = "ToneBlaster/Projectile/Projectile Config")]
public class ProjectileConfig : ScriptableObject
{
    public float launchSpeed = 14f;
    public float cooldown = 0.3f;
    public float impactRadius = 3f;
    public float maxKnockback = 8f;
    
    public float flightTime = 1.2f;
    public float targetGroundY = -4.2f;
}
