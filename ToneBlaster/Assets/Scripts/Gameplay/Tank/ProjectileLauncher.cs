using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Rigidbody2D projectilePrefab;

    [SerializeField] private TankInputProvider inputSourceProvider;
    [SerializeField] private TankController tankController;

    [SerializeField] private ProjectileConfig projectileConfig;
    [SerializeField] private NoteHoldConfig noteHoldConfig;

    [SerializeField] private VoiceNoteSelector voiceNoteSelector;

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
        if (shotActive)
        {
            return;
        }

        if (ShouldAutoFire())
        {
            TryFire();
            voiceNoteSelector.ClearSelectedNote();
            return;
        }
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
        if (projectileConfig == null)
        {
            return;
        }

        if (projectilePrefab == null)
        {
            return;
        }

        if (muzzlePoint == null)
        {
            return;
        }

        if (Time.time < lastShotTime + projectileConfig.cooldown)
        {
            return;
        }

        lastShotTime = Time.time;
        shotActive = true;

        Rigidbody2D projectileRb = Instantiate(
            projectilePrefab,
            muzzlePoint.position,
            Quaternion.identity
        );

        ApplyLaunchVelocity(projectileRb);

        Projectile projectile = projectileRb.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(tankController, projectileConfig);
            projectile.Destroyed += HandleProjectileDestroyed;
        }
    }

    private void HandleProjectileDestroyed()
    {
        shotActive = false;
    }

    private void ApplyLaunchVelocity(Rigidbody2D projectileRb)
    {
        if (voiceNoteSelector != null && voiceNoteSelector.HasSelectedNote)
        {
            NoteMapping selectedNote = voiceNoteSelector.CurrentNote;

            if (selectedNote != null)
            {
                Vector2 startPosition = muzzlePoint.position;

                Vector2 targetPosition = new Vector2(
                    selectedNote.landingX,
                    projectileConfig.targetGroundY
                );

                float gravity = Mathf.Abs(Physics2D.gravity.y);

                Vector2 launchVelocity = ProjectileTrajectoryUtility.CalculateLaunchVelocity(
                    startPosition,
                    targetPosition,
                    gravity,
                    projectileConfig.flightTime
                );

                projectileRb.velocity = launchVelocity;
                return;
            }
        }

        projectileRb.velocity = (Vector2)gunPivot.right * projectileConfig.launchSpeed;
    }
}