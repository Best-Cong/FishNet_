using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class ServerManager : NetworkBehaviour
{
    public ServerCanvas ServerCanvas;

    public NetworkObject[] Spawners;
    public NetworkObject[] SpawnerPrefabs;
    public override void OnStartServer()
    {
        base.OnStartServer();
        if (!IsServerInitialized) return;
        ServerCanvas ServerCanvas = Instantiate(this.ServerCanvas);
        ServerCanvas.serverManager = this;
        this.ServerCanvas = ServerCanvas;
    }

    public void _ResetSpawner()
    {
        if (Spawners != null)
        {
            for (int i = 0; i < Spawners.Length; i++)
            {
                if (Spawners[i] != null)
                {
                    Spawners[i].GetComponent<Spawner>()._ReloadEnemy();
                    Destroy(Spawners[i].gameObject);
                }
            }
        }
        Spawners = new NetworkObject[SpawnerPrefabs.Length];
        for (int i = 0; i < SpawnerPrefabs.Length; i++)
        {
            Destroy(Spawners[i]);
            NetworkObject Spawner = Instantiate(SpawnerPrefabs[i]);
            Spawners[i] = Spawner;
            Spawn(Spawner);
        }
    }
}
