using UnityEngine;
using System;

using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private TankController ownerTank;
    private ProjectileConfig projectileConfig;

    public event Action Destroyed;

    public void Initialize(TankController tank, ProjectileConfig config)
    {
        ownerTank = tank;
        projectileConfig = config;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            Vector2 impactPoint = transform.position;

            RaiseImpactEvent(impactPoint);
            ApplyKnockback(impactPoint);

            Destroyed?.Invoke();
            Destroy(gameObject);
        }
    }

    private void RaiseImpactEvent(Vector2 impactPoint)
    {
        if (projectileConfig == null)
        {
            return;
        }

        ImpactData impactData = new ImpactData
        {
            Position = impactPoint,
            Radius = projectileConfig.impactRadius,
            MaxDamage = 100f,
            SourceTank = ownerTank
        };

        ProjectileImpactEvents.RaiseImpactOccurred(impactData);
    }

    private void ApplyKnockback(Vector2 impactPoint)
    {
        if (ownerTank == null || projectileConfig == null)
        {
            return;
        }

        Rigidbody2D tankRb = ownerTank.GetComponent<Rigidbody2D>();

        if (tankRb == null)
        {
            return;
        }

        float distance = Vector2.Distance(tankRb.position, impactPoint);

        if (distance > projectileConfig.impactRadius)
        {
            return;
        }

        float strength = 1f - (distance / projectileConfig.impactRadius);
        float force = strength * projectileConfig.maxKnockback;
        float direction = Mathf.Sign(tankRb.position.x - impactPoint.x);

        tankRb.AddForce(new Vector2(direction * force, 0f), ForceMode2D.Impulse);
    }
}