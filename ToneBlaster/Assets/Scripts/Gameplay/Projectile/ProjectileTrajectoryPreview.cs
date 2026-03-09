using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileTrajectoryPreview : MonoBehaviour
{
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private ProjectileConfig projectileConfig;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private Transform landingMarker;
    [SerializeField] private KeyboardNoteSelector keyboardNoteSelector;

    [SerializeField] private int pointCount = 30;
    [SerializeField] private float timeStep = 0.1f;

    private void Update()
    {
        DrawTrajectory();
    }

    private void DrawTrajectory()
    {
        Vector2 startPosition = muzzlePoint.position;
        Vector2 startVelocity = GetLaunchVelocity(startPosition);
        Vector2 gravity = Physics2D.gravity;

        lineRenderer.positionCount = pointCount;

        bool foundLandingPoint = false;

        for (int i = 0; i < pointCount; i++)
        {
            float time = i * timeStep;

            Vector2 point = startPosition + startVelocity * time + 0.5f * gravity * time * time;

            lineRenderer.SetPosition(i, point);

            if (i > 0)
            {
                Vector2 previousPoint = lineRenderer.GetPosition(i - 1);
                Vector2 direction = point - previousPoint;
                float distance = direction.magnitude;

                RaycastHit2D hit = Physics2D.Raycast(previousPoint, direction.normalized, distance);

                if (hit.collider != null && hit.collider.CompareTag("Ground"))
                {
                    lineRenderer.positionCount = i + 1;
                    lineRenderer.SetPosition(i, hit.point);

                    if (landingMarker != null)
                    {
                        landingMarker.position = new Vector3(hit.point.x, hit.point.y, 0f);
                    }

                    foundLandingPoint = true;
                    break;
                }
            }
        }

        if (landingMarker != null)
        {
            landingMarker.gameObject.SetActive(foundLandingPoint);
        }
    }

    private Vector2 GetLaunchVelocity(Vector2 startPosition)
    {
        if (keyboardNoteSelector != null && keyboardNoteSelector.HasSelectedNote)
        {
            NoteMapping selectedNote = keyboardNoteSelector.CurrentNote;

            if (selectedNote != null)
            {
                Vector2 targetPosition = new Vector2(selectedNote.landingX, projectileConfig.targetGroundY);

                float gravity = Mathf.Abs(Physics2D.gravity.y);

                return ProjectileTrajectoryUtility.CalculateLaunchVelocity(startPosition, targetPosition, gravity, projectileConfig.flightTime);
            }
        }

        return (Vector2)gunPivot.right * projectileConfig.launchSpeed;
    }
}
