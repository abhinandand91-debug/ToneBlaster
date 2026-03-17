using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform gunPivot;
    [SerializeField] private TankInputProvider inputSourceProvider;
    [SerializeField] private TankConfig tankConfig;
    [SerializeField] private VoiceNoteSelector voiceNoteSelector;
    [SerializeField] private ProjectileConfig projectileConfig;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private PlayerId playerId;

    private ITankInputSource inputSource;

    public TankConfig TankConfig
    {
        get { return tankConfig; }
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

        if (voiceNoteSelector != null && voiceNoteSelector.HasSelectedNote)
        {
            ApplySelectedNoteAngle();
            return;
        }

        if (inputSource == null)
        {
            return;
        }

        HandleAim(inputSource.GetInputState());
    }

    private void FixedUpdate()
    {
        if (IsTurnBlocked())
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        if (inputSource == null)
        {
            return;
        }

        HandleMovement(inputSource.GetInputState());
    }

    private bool IsTurnBlocked()
    {
        if (turnManager == null)
        {
            return false;
        }

        return turnManager.IsPlayersTurn(playerId) == false;
    }

    private void HandleMovement(TankInputState inputState)
    {
        float move = inputState.MoveAxis;
        rb.velocity = new Vector2(move * tankConfig.moveSpeed, rb.velocity.y);
    }

    private void HandleAim(TankInputState inputState)
    {
        float input = inputState.AimAxis;

        if (input == 0f)
        {
            return;
        }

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
        if (voiceNoteSelector == null || projectileConfig == null || muzzlePoint == null)
        {
            return;
        }

        NoteMapping selectedNote = voiceNoteSelector.CurrentNote;

        if (selectedNote == null)
        {
            return;
        }

        float direction = tankConfig.shootDirection;
        Vector2 startPosition = muzzlePoint.position;
        Vector2 targetPosition = new Vector2(transform.position.x + selectedNote.landingX * direction, projectileConfig.targetGroundY);
        float gravity = Mathf.Abs(Physics2D.gravity.y);

        Vector2 velocity = ProjectileTrajectoryUtility.CalculateLaunchVelocity(startPosition, targetPosition, gravity, projectileConfig.flightTime);
        float angle = ProjectileTrajectoryUtility.CalculateLaunchAngle(velocity);

        gunPivot.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}