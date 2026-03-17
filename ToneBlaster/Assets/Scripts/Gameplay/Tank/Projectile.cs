    using UnityEngine;
    using System;

    public class Projectile : MonoBehaviour
    {
        private TankController ownerTank;
        private ProjectileConfig projectileConfig;

        public Action<Projectile> Destroyed;
        private bool hasImpacted = false;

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

            Debug.Log("Collision with: " + collision.collider.name);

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

        private void ApplyKnockback(Vector2 impactPoint)
        {
            
            Rigidbody2D tankRb = ownerTank.GetComponent<Rigidbody2D>();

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