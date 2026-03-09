using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Rigidbody2D projectilePrefab;
    [SerializeField] private TankInputProvider inputSourceProvider;
    [SerializeField] private TankController tankController;
    [SerializeField] private ProjectileConfig projectileConfig;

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

        Projectile projectile = projectileRb.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(tankController, projectileConfig);
        }
    }
}