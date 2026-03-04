using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Rigidbody2D projectilePrefab;

    [SerializeField] private float launchSpeed = 14f;
    [SerializeField] private float cooldown = 0.3f;

    private float lastShotTime = -999f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryFire();
        }
    }

    private void TryFire()
    {
        if (Time.time < lastShotTime + cooldown)
        {
            return;
        }

        lastShotTime = Time.time;

        Rigidbody2D projectile = Instantiate(projectilePrefab, muzzlePoint.position, Quaternion.identity);

        projectile.velocity = (Vector2)gunPivot.right * launchSpeed;
    }
}