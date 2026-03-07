using UnityEngine;

public class KeyboardTankInput : MonoBehaviour, ITankInputSource
{
    [SerializeField] private KeyCode moveLeftKey = KeyCode.A;
    [SerializeField] private KeyCode moveRightKey = KeyCode.D;
    [SerializeField] private KeyCode aimUpKey = KeyCode.W;
    [SerializeField] private KeyCode aimDownKey = KeyCode.S;
    [SerializeField] private KeyCode fireKey = KeyCode.Space;

    private TankInputState currentInputState;

    private void Update()
    {
        currentInputState = BuildInputState();
    }

    public TankInputState GetInputState()
    {
        return currentInputState;
    }

    private TankInputState BuildInputState()
    {
        TankInputState inputState = new TankInputState();

        if (Input.GetKey(moveLeftKey))
        {
            inputState.MoveAxis = -1f;
        }
        else if (Input.GetKey(moveRightKey))
        {
            inputState.MoveAxis = 1f;
        }
        else
        {
            inputState.MoveAxis = 0f;
        }

        if (Input.GetKey(aimUpKey))
        {
            inputState.AimAxis = 1f;
        }
        else if (Input.GetKey(aimDownKey))
        {
            inputState.AimAxis = -1f;
        }
        else
        {
            inputState.AimAxis = 0f;
        }

        if (Input.GetKeyDown(fireKey))
        {
            inputState.FirePressed = true;
        }
        else
        {
            inputState.FirePressed = false;
        }

        return inputState;
    }
}