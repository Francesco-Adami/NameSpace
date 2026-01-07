using ArtLake.Core;
using System;
using UnityEngine;

public class PlayerNarratorSystem : MonoBehaviour, IObserver
{
    [SerializeField] private Subject subject;

    private void OnEnable()
    {
        if (subject != null)
        {
            subject.RegisterObserver(this);
        }
    }

    private void OnDisable()
    {
        if (subject != null)
        {
            subject.UnregisterObserver(this);
        }
    }

    public void OnNotify<T>(T action) where T : Enum
    {
        //Debug.Log($"Narrator received {action.GetType()}: {action}");

        if (action is PlayerActions playerAction)
        {
            HandlePlayerAction(playerAction);
        }
        else
        {
            Debug.LogWarning($"Narrator received unsupported action type: {action.GetType()}");
        }
    }

    // HANDLER METHODS
    #region HANDLER METHODS
    private void HandlePlayerAction(PlayerActions playerAction)
    {
        switch (playerAction)
        {
            case PlayerActions.Spawn:
                Debug.Log("Player has spawned.");
                break;
            case PlayerActions.Move:
                Debug.Log("Player is moving.");
                break;
            case PlayerActions.Jump:
                break;
            case PlayerActions.Attack:
                break;
            case PlayerActions.Defend:
                break;
            case PlayerActions.Heal:
                break;
            case PlayerActions.TakeDamage:
                break;
            default:
                Debug.LogWarning($"Unknown PlayerAction: {playerAction}");
                break;
        }
    }
    #endregion
}
