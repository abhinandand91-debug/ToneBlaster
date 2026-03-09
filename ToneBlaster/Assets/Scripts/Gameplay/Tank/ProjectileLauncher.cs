using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Rigidbody2D projectilePrefab;
    [SerializeField] private TankInputProvider inputSourceProvider;
    [SerializeField] private TankController tankController;
    [SerializeField] private ProjectileConfig projectileConfig;
    [SerializeField] private KeyboardNoteSelector keyboardNoteSelector;


    private ITankInputSource inputSource;
    private float lastShotTime = -999f;

    private void Awake()
    {
        inputSource = inputSourceProvider;
    }

    private void Update()
    {
        if (inputSource == null)
        {
            Debug.Log("ProjectileLauncher: inputSource is null");
            return;
        }

        TankInputState inputState = inputSource.GetInputState();

        if (inputState.FirePressed)
        {
            Debug.Log("ProjectileLauncher: FirePressed detected");
            TryFire();
        }
        
    }

    private void TryFire()
    {
        if (Time.time < lastShotTime + projectileConfig.cooldown)
        {
            return;
        }

        lastShotTime = Time.time;

        Rigidbody2D projectileRb = Instantiate(projectilePrefab, muzzlePoint.position, Quaternion.identity);

        projectileRb.velocity = (Vector2)gunPivot.right * projectileConfig.launchSpeed;

        ApplyLaunchVelocity(projectileRb);

        Projectile projectile = projectileRb.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(tankController, projectileConfig);
        }
        
    }
    
    private void ApplyLaunchVelocity(Rigidbody2D projectileRb)
    {
        if (keyboardNoteSelector != null && keyboardNoteSelector.HasSelectedNote)
        {
            NoteMapping selectedNote = keyboardNoteSelector.CurrentNote;

            if (selectedNote != null)
            {
                Vector2 startPosition = muzzlePoint.position;
                
                Vector2 targetPosition = new Vector2(selectedNote.landingX, projectileConfig.targetGroundY);

                float gravity = Mathf.Abs(Physics2D.gravity.y * projectileRb.gravityScale);

                Vector2 velocity = ProjectileTrajectoryUtility.CalculateLaunchVelocity(startPosition, targetPosition, gravity, projectileConfig.flightTime);

                projectileRb.velocity = velocity;

                Debug.Log("Fired using note: " + selectedNote.noteName + " LandingX: " + selectedNote.landingX);
                
                return;
            }
        }

        projectileRb.velocity = (Vector2)gunPivot.right * projectileConfig.launchSpeed;
    }
    
}