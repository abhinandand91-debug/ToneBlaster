using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform gunPivot;
    [SerializeField] private MonoBehaviour inputSourceBehaviour;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float aimSpeed = 90f;
    [SerializeField] private float minAngle = 10f;
    [SerializeField] private float maxAngle = 80f;

    private ITankInputSource inputSource;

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
        HandleAim(inputState);
    }

    private void FixedUpdate()
    {
        if (inputSource == null)
        {
            return;
        }

        TankInputState inputState = inputSource.GetInputState();
        HandleMovement(inputState);
    }

    private void HandleMovement(TankInputState inputState)
    {
        float move = inputState.MoveAxis;

        rb.velocity = new Vector2(move * moveSpeed, 0f);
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

        z += input * aimSpeed * Time.deltaTime;
        z = Mathf.Clamp(z, minAngle, maxAngle);

        gunPivot.localRotation = Quaternion.Euler(0f, 0f, z);
    }
}