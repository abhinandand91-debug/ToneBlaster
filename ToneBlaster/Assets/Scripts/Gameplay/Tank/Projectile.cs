using UnityEngine;

public class Projectile : MonoBehaviour
{
    private TankController targetTank;
    private ProjectileConfig projectileConfig;

    public void Initialize(TankController tank, ProjectileConfig config)
    {
        targetTank = tank;
        projectileConfig = config;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            Vector2 impactPoint = transform.position;

            ApplyKnockback(impactPoint);

            Destroy(gameObject);
        }
    }

    private void ApplyKnockback(Vector2 impactPoint)
    {
        if (targetTank == null || projectileConfig == null)
        {
            return;
        }

        Rigidbody2D tankRb = targetTank.GetComponent<Rigidbody2D>();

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