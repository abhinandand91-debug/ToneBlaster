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
    [SerializeField] private NoteHoldConfig noteHoldConfig;

    private ITankInputSource inputSource;
    private float lastShotTime = -999f;

    private void Awake()
    {
        inputSource = inputSourceProvider;
    }

    private void Update()
    {
        if (ShouldAutoFire())
        {
            TryFire();
            keyboardNoteSelector.ClearSelectedNote();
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

    private bool ShouldAutoFire()
    {
        if (keyboardNoteSelector == null)
        {
            return false;
        }

        if (noteHoldConfig == null)
        {
            return false;
        }

        if (keyboardNoteSelector.HasSelectedNote == false)
        {
            return false;
        }

        if (keyboardNoteSelector.CurrentHoldTime < noteHoldConfig.requiredHoldTime)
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

        LogSelectedNote();
    }

    private void LogSelectedNote()
    {
        if (keyboardNoteSelector == null)
        {
            return;
        }

        NoteMapping note = keyboardNoteSelector.CurrentNote;

        if (note == null)
        {
            return;
        }

        Debug.Log("Projectile fired using note: " + note.noteName + " | Hold Time: " + keyboardNoteSelector.CurrentHoldTime.ToString("F2")
        );
    }
}