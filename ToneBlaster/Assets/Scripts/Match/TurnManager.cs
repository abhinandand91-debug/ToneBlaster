using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    [SerializeField] private PlayerId currentTurn = PlayerId.PlayerOne;

    public PlayerId CurrentTurn
    {
        get
        {
            return currentTurn;
        }
    }

    public bool IsPlayersTurn(PlayerId playerId)
    {
        return currentTurn == playerId;
    }

    public void EndTurn()
    {
        if (currentTurn == PlayerId.PlayerOne)
        {
            currentTurn = PlayerId.PlayerTwo;
        }
        else
        {
            currentTurn = PlayerId.PlayerOne;
        }

        Debug.Log("Turn switched to: " + currentTurn);
    }
}