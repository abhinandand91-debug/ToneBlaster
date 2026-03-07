using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Projectile hit: " + collision.collider.name + " | Tag: " + collision.collider.tag);

        if (collision.collider.CompareTag("Ground"))
        {
            Debug.Log("Ground hit confirmed. Destroying projectile.");

            Destroy(gameObject);
        }
    }
}
