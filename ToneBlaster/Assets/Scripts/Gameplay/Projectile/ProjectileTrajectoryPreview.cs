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

    [SerializeField] private VoiceNoteSelector voiceNoteSelector;
    [SerializeField] private TankInputProvider inputSourceProvider;
    [SerializeField] private ProjectileLauncher projectileLauncher;

    [SerializeField] private int pointCount = 30;
    [SerializeField] private float timeStep = 0.1f;

    private ITankInputSource inputSource;

    private void Awake()
    {
        inputSource = inputSourceProvider;
    }

    private void Update()
    {
        if (projectileLauncher != null && projectileLauncher.ShotActive)
        {
            HidePreview();
            return;
        }

        if (ShouldShowPreview() == false)
        {
            HidePreview();
            return;
        }

        if (muzzlePoint == null || projectileConfig == null || lineRenderer == null)
        {
            HidePreview();
            return;
        }

        DrawTrajectory();
    }

    private bool ShouldShowPreview()
    {
        if (voiceNoteSelector != null && voiceNoteSelector.HasSelectedNote)
        {
            return true;
        }

        if (inputSource != null)
        {
            TankInputState inputState = inputSource.GetInputState();

            if (Mathf.Abs(inputState.AimAxis) > 0.01f)
            {
                return true;
            }
        }

        return false;
    }

    private void HidePreview()
    {
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 0;
        }

        if (landingMarker != null)
        {
            landingMarker.gameObject.SetActive(false);
        }
    }

    private void DrawTrajectory()
    {
        Vector2 startPosition = muzzlePoint.position;
        Vector2 startVelocity = GetLaunchVelocity(startPosition);
        Vector2 gravity = Physics2D.gravity;

        lineRenderer.positionCount = pointCount;

        for (int i = 0; i < pointCount; i++)
        {
            float time = i * timeStep;

            Vector2 point =
                startPosition +
                startVelocity * time +
                0.5f * gravity * time * time;

            lineRenderer.SetPosition(i, point);
        }

        if (landingMarker != null)
        {
            landingMarker.gameObject.SetActive(true);
        }
    }

    private Vector2 GetLaunchVelocity(Vector2 startPosition)
    {
        if (voiceNoteSelector != null && voiceNoteSelector.HasSelectedNote)
        {
            NoteMapping selectedNote = voiceNoteSelector.CurrentNote;

            if (selectedNote != null)
            {
                Vector2 targetPosition = new Vector2(
                    selectedNote.landingX,
                    projectileConfig.targetGroundY
                );

                float gravity = Mathf.Abs(Physics2D.gravity.y);

                return ProjectileTrajectoryUtility.CalculateLaunchVelocity(
                    startPosition,
                    targetPosition,
                    gravity,
                    projectileConfig.flightTime
                );
            }
        }

        return (Vector2)gunPivot.right * projectileConfig.launchSpeed;
    }
}