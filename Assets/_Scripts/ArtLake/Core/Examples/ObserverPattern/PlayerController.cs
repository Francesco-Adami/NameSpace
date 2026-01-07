using ArtLake.Core;
using UnityEngine;

public class PlayerController : Subject
{
    private void Start()
    {
        Notify(PlayerActions.Spawn);
        KillEnemy();
    }

    private void Update()
    {
        //Notify(PlayerActions.Move);
    }

    public void KillEnemy()
    {
        Notify(EnemyAction.Die);
    }
}
