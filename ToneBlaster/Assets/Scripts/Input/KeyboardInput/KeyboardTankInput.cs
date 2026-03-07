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

        if (currentInputState.MoveAxis != 0)
        {
            Debug.Log("Move Input: " + currentInputState.MoveAxis);
        }

        if (currentInputState.AimAxis != 0)
        {
            Debug.Log("Aim Input: " + currentInputState.AimAxis);
        }

        if (currentInputState.FirePressed)
        {
            Debug.Log("Fire Pressed");
        }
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