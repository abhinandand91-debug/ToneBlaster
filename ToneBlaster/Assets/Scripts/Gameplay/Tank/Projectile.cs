using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float impactRadius = 3f;
    [SerializeField] private float maxKnockback = 8f;

    private TankController targetTank;

    public void Initialize(TankController tank)
    {
        targetTank = tank;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            ApplyKnockback();
            Destroy(gameObject);
        }
    }

    private void ApplyKnockback()
    {
        if (targetTank == null)
        {
            return;
        }

        Rigidbody2D tankRb = targetTank.GetComponent<Rigidbody2D>();

        if (tankRb == null)
        {
            return;
        }

        Vector2 impactPoint = transform.position;

        float distance = Vector2.Distance(tankRb.position, impactPoint);

        if (distance > impactRadius)
        {
            return;
        }

        float strength = 1f - (distance / impactRadius);
        float force = strength * maxKnockback;

        float direction = Mathf.Sign(tankRb.position.x - impactPoint.x);

        Vector2 knockback = new Vector2(direction * force, 0f);

        tankRb.AddForce(knockback, ForceMode2D.Impulse);
    }
}