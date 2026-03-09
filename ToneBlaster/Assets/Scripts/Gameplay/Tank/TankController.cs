using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform gunPivot;
    [SerializeField] private TankInputProvider inputSourceProvider;
    [SerializeField] private TankConfig tankConfig;
    [SerializeField] private KeyboardNoteSelector keyboardNoteSelector;
    [SerializeField] private ProjectileConfig projectileConfig;
    [SerializeField] private Transform muzzlePoint;

    private ITankInputSource inputSource;

    private void Awake()
    {
        inputSource = inputSourceProvider;
    }

    private void Update()
    {
        if (keyboardNoteSelector != null && keyboardNoteSelector.HasSelectedNote)
        {
            ApplySelectedNoteAngle();
            return;
        }
        
        TankInputState inputState = inputSource.GetInputState();
        HandleAim(inputState);
    }

    private void FixedUpdate()
    {
        TankInputState inputState = inputSource.GetInputState();
        HandleMovement(inputState);
    }

    private void HandleMovement(TankInputState inputState)
    {
        float move = inputState.MoveAxis;

        rb.velocity = new Vector2(move * tankConfig.moveSpeed, rb.velocity.y);
    }

    private void HandleAim(TankInputState inputState)
    {
        float input = inputState.AimAxis;
        

        float z = gunPivot.localEulerAngles.z;

        if (z > 180f)
        {
            z -= 360f;
        }

        z += input * tankConfig.aimSpeed * Time.deltaTime;
        z = Mathf.Clamp(z, tankConfig.minAngle, tankConfig.maxAngle);

        gunPivot.localRotation = Quaternion.Euler(0f, 0f, z);
    }

    private void ApplySelectedNoteAngle()
    {
        NoteMapping selectedNote = keyboardNoteSelector.CurrentNote;

        Vector2 startPosition = muzzlePoint.position;

        Vector2 targetPosition = new Vector2(selectedNote.landingX, projectileConfig.targetGroundY);

        float gravity = Mathf.Abs(Physics2D.gravity.y);

        Vector2 launchVelocity = ProjectileTrajectoryUtility.CalculateLaunchVelocity(startPosition, targetPosition, gravity, projectileConfig.flightTime);

        float launchAngle = ProjectileTrajectoryUtility.CalculateLaunchAngle(launchVelocity);

        gunPivot.localRotation = Quaternion.Euler(0f, 0f, launchAngle);
    }
}