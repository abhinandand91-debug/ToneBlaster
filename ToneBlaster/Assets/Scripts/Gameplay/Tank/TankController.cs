using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform gunPivot;
    [SerializeField] private MonoBehaviour inputSourceBehaviour;
    [SerializeField] private TankConfig tankConfig;
    [SerializeField] private KeyboardNoteSelector keyboardNoteSelector;

    private ITankInputSource inputSource;

    private void Awake()
    {
        inputSource = inputSourceBehaviour as ITankInputSource;
    }

    private void Update()
    {
        if (keyboardNoteSelector != null && keyboardNoteSelector.HasSelectedNote)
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
        if (inputSource == null)
        {
            return;
        }

        HandleMovement(inputSource.GetInputState());
    }

    private void HandleMovement(TankInputState inputState)
    {
        rb.velocity = new Vector2(inputState.MoveAxis * tankConfig.moveSpeed, 0f);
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
        NoteMapping selectedNote = keyboardNoteSelector.CurrentNote;

        if (selectedNote == null)
        {
            return;
        }

        gunPivot.localRotation = Quaternion.Euler(0f, 0f, selectedNote.angle);
    }
}