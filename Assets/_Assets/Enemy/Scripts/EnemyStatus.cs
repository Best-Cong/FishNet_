using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStatus : StatusBase
{
    public Spawner spawner;
    public int EnemyNumber;
    public override void UpdateCurrentHP(float back, float next, bool isServer)
    {
        base.UpdateCurrentHP(back, next, isServer);
        if (IsDie) this._Die();
    }
    public override void UpdateMaxHP(float back, float next, bool isServer)
    {
        base.UpdateMaxHP(back, next, isServer);
    }
    private void _Die()
    {
        Debug.Log("EnemyDie");
        ServerManager.Despawn(gameObject);
        spawner._EnemyDie(EnemyNumber);
    }
}
