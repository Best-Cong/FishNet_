using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class Spawner : NetworkBehaviour
{
    public NetworkObject EnemyPrefabs;
    public NetworkObject Enemy;
    public override void OnStartServer()
    {
        base.OnStartServer();
        Vector3 pos = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
        Enemy = Instantiate(this.EnemyPrefabs, pos, transform.rotation);
        Spawn(Enemy);
    }
    private void OnDestroy()
    {
        ServerManager.Despawn(Enemy);
    }
}
