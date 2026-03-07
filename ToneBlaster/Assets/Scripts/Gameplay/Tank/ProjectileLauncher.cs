using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Rigidbody2D projectilePrefab;
    [SerializeField] private MonoBehaviour inputSourceBehaviour;

    [SerializeField] private float launchSpeed = 14f;
    [SerializeField] private float cooldown = 0.3f;

    private ITankInputSource inputSource;
    private float lastShotTime = -999f;

    private void Awake()
    {
        inputSource = inputSourceBehaviour as ITankInputSource;
    }

    private void Update()
    {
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