using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;

    [SerializeField] private ProjectilePool projectilePool;

    [SerializeField] private TankInputProvider inputSourceProvider;
    [SerializeField] private TankController tankController;

    [SerializeField] private ProjectileConfig projectileConfig;
    [SerializeField] private NoteHoldConfig noteHoldConfig;

    [SerializeField] private VoiceNoteSelector voiceNoteSelector;

    [SerializeField] private TurnManager turnManager;
    [SerializeField] private PlayerId playerId;

    private ITankInputSource inputSource;

    private float lastShotTime = -999f;
    private bool shotActive;

    public bool ShotActive
    {
        get { return shotActive; }
    }

    private void Awake()
    {
        inputSource = inputSourceProvider;
    }

    private void Update()
    {
        if (IsTurnBlocked())
        {
            return;
        }

        if (shotActive)
        {
            return;
        }

        if (ShouldAutoFire())
        {
            NoteEventSystem.RaiseNoteFired(
                voiceNoteSelector.CurrentNote.noteName,
                voiceNoteSelector.CurrentHoldTime
            );

            TryFire();
            voiceNoteSelector.ClearSelectedNote();
            return;
        }

        if (inputSource == null)
        {
            return;
        }

        TankInputState inputState = inputSource.GetInputState();

        if (inputState.FirePressed)
        {
            TryFire();
        }
    }

    private bool IsTurnBlocked()
    {
        if (turnManager == null)
        {
            return false;
        }

        return turnManager.IsPlayersTurn(playerId) == false;
    }

    private bool ShouldAutoFire()
    {
        if (voiceNoteSelector == null)
        {
            return false;
        }

        if (noteHoldConfig == null)
        {
            return false;
        }

        if (voiceNoteSelector.HasSelectedNote == false)
        {
            return false;
        }

        if (voiceNoteSelector.CurrentHoldTime < noteHoldConfig.requiredHoldTime)
        {
            return false;
        }

        return true;
    }

    private void TryFire()
    {
        if (projectilePool == null || projectileConfig == null || muzzlePoint == null)
        {
            return;
        }

        if (Time.time < lastShotTime + projectileConfig.cooldown)
        {
            return;
        }

        lastShotTime = Time.time;
        shotActive = true;

        Rigidbody2D projectileRb = projectilePool.Get();

        projectileRb.transform.position = muzzlePoint.position;
        projectileRb.transform.rotation = Quaternion.identity;

        projectileRb.velocity = Vector2.zero;
        projectileRb.angularVelocity = 0f;

        ApplyLaunchVelocity(projectileRb);

        Projectile projectile = projectileRb.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(tankController, projectileConfig);
            projectile.Destroyed += HandleProjectileDestroyed;
        }
    }

    private void HandleProjectileDestroyed(Projectile projectile)
    {
        projectile.Destroyed -= HandleProjectileDestroyed;

        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

        if (rb != null && projectilePool != null)
        {
            projectilePool.Release(rb);
        }

        shotActive = false;

        if (turnManager != null)
        {
            turnManager.EndTurn();
        }
    }

    private void ApplyLaunchVelocity(Rigidbody2D projectileRb)
    {
        if (voiceNoteSelector != null && voiceNoteSelector.HasSelectedNote)
        {
            NoteMapping selectedNote = voiceNoteSelector.CurrentNote;

            if (selectedNote != null)
            {
                Vector2 startPosition = muzzlePoint.position;

                float shootDirection = 1f;
                if (tankController != null && tankController.TankConfig != null)
                {
                    shootDirection = tankController.TankConfig.shootDirection;
                }

                float tankX = tankController != null ? tankController.transform.position.x : startPosition.x;

                Vector2 targetPosition = new Vector2(
                    tankX + selectedNote.landingX * shootDirection,
                    projectileConfig.targetGroundY
                );

                float gravity = Mathf.Abs(Physics2D.gravity.y);

                Vector2 velocity = ProjectileTrajectoryUtility.CalculateLaunchVelocity(
                    startPosition,
                    targetPosition,
                    gravity,
                    projectileConfig.flightTime
                );

                projectileRb.velocity = velocity;

                float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
                projectileRb.rotation = angle;

                return;
            }
        }

        Vector2 fallbackDirection = ((Vector2)gunPivot.right).normalized;
        Vector2 velocityFallback = fallbackDirection * projectileConfig.launchSpeed;

        projectileRb.velocity = velocityFallback;

        float angleFallback = Mathf.Atan2(velocityFallback.y, velocityFallback.x) * Mathf.Rad2Deg;
        projectileRb.rotation = angleFallback;
    }
}