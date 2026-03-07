using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankInputProvider : MonoBehaviour, ITankInputSource
{
    [SerializeField] private TankInputSelectionConfig inputSelectionConfig;
    [SerializeField] private KeyboardTankInput keyboardTankInput;

    public TankInputState GetInputState()
    {
        ITankInputSource activeInputSource = GetActiveInputSource();

        if (activeInputSource == null)
        {
            return new TankInputState();
        }

        return activeInputSource.GetInputState();
    }

    private ITankInputSource GetActiveInputSource()
    {
        if (inputSelectionConfig == null)
        {
            return keyboardTankInput;
        }

        if (inputSelectionConfig.InputMode == TankInputMode.Keyboard)
        {
            return keyboardTankInput;
        }

        return null;
    }
}