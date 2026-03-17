using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private TankController ownerTank;
    private ProjectileConfig projectileConfig;

    public Action<Projectile> Destroyed;

    private bool hasImpacted;

    public void Initialize(TankController tank, ProjectileConfig config)
    {
        ownerTank = tank;
        projectileConfig = config;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasImpacted)
        {
            return;
        }

        hasImpacted = true;

        Vector2 impactPoint = transform.position;
        RaiseImpactEvent(impactPoint);

        Destroyed?.Invoke(this);
        Destroy(gameObject);
    }

    private void RaiseImpactEvent(Vector2 impactPoint)
    {
        ImpactData impactData = new ImpactData
        {
            Position = impactPoint,
            Radius = projectileConfig.impactRadius,
            MaxDamage = 100f,
            SourceTank = ownerTank
        };

        ProjectileImpactEvents.RaiseImpactOccurred(impactData);
    }
}