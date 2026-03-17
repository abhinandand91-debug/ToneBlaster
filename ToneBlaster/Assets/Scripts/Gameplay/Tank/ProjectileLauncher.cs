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

    public bool ShotActive => shotActive;

    private void Awake()
    {
        inputSource = inputSourceProvider;
    }

    private void Update()
    {
        if (shotActive)
        {
            return;
        }

        if (IsTurnBlocked())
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
        if (voiceNoteSelector.HasSelectedNote == false)
        {
            return false;
        }

        return voiceNoteSelector.CurrentHoldTime >= noteHoldConfig.requiredHoldTime;
    }

    private void TryFire()
    {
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
        projectilePool.Release(rb);

        shotActive = false;

        if (turnManager != null)
        {
            turnManager.EndTurn();
        }
    }

    private void ApplyLaunchVelocity(Rigidbody2D projectileRb)
    {
        if (voiceNoteSelector.HasSelectedNote == false)
        {
            ApplyFallbackLaunchVelocity(projectileRb);
            return;
        }

        NoteMapping selectedNote = voiceNoteSelector.CurrentNote;

        if (selectedNote == null)
        {
            ApplyFallbackLaunchVelocity(projectileRb);
            return;
        }

        Vector2 startPosition = muzzlePoint.position;

        float shootDirection = tankController.TankConfig.shootDirection;
        float tankX = tankController.transform.position.x;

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
    }

    private void ApplyFallbackLaunchVelocity(Rigidbody2D projectileRb)
    {
        Vector2 direction = ((Vector2)gunPivot.right).normalized;
        Vector2 velocity = direction * projectileConfig.launchSpeed;

        projectileRb.velocity = velocity;

        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        projectileRb.rotation = angle;
    }
}