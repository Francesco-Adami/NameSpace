using ArtLake.Core;
using System;
using UnityEngine;

public class UIHud : MonoBehaviour, IObserver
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
        Debug.Log($"UIHud received {action.GetType()}: {action}");

        if (action is EnemyAction enemyAction)
        {
            HandleEnemyAction(enemyAction);
        }
        else if (action is PlayerActions playerAction)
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
                break;
            case PlayerActions.Move:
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
                Debug.LogWarning($"UIHud received unsupported player action: {playerAction}");
                break;
        }
    }
    private void HandleEnemyAction(EnemyAction enemyAction)
    {
        switch (enemyAction)
        {
            case EnemyAction.Spawn:
                break;
            case EnemyAction.Move:
                break;
            case EnemyAction.Attack:
                break;
            case EnemyAction.Defend:
                break;
            case EnemyAction.TakeDamage:
                break;
            case EnemyAction.Die:
                break;
            default:
                Debug.LogWarning($"UIHud received unsupported enemy action: {enemyAction}");
                break;
        }
    }
    #endregion
}
