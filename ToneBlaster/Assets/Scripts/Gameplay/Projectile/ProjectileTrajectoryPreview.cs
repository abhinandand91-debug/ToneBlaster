using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileTrajectoryPreview : MonoBehaviour
{
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private ProjectileConfig projectileConfig;
    [SerializeField] private LineRenderer lineRenderer;

    [SerializeField] private int pointCount = 30;
    [SerializeField] private float timeStep = 0.1f;

    private void Update()
    {
        if (gunPivot == null || muzzlePoint == null || projectileConfig == null || lineRenderer == null)
        {
            return;
        }

        DrawTrajectory();
    }

    private void DrawTrajectory()
    {
        Vector2 startPosition = muzzlePoint.position;
        Vector2 startVelocity = (Vector2)gunPivot.right * projectileConfig.launchSpeed;
        Vector2 gravity = Physics2D.gravity;

        lineRenderer.positionCount = pointCount;

        for (int i = 0; i < pointCount; i++)
        {
            float time = i * timeStep;

            Vector2 point = startPosition + startVelocity * time + 0.5f * gravity * time * time;

            lineRenderer.SetPosition(i, point);
        }
    }
}
