using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using System;

public class Spawner : NetworkBehaviour
{
    public NetworkObject EnemyPrefabs;
    public float TimeSpawner = 100f;
    public float distanceCheckTarget = 50f;
    public EnemyConfig[] enemyConfig;
    public override void OnStartServer()
    {
        base.OnStartServer();
        this._SpawnEnemy();
    }
    public void _ReloadEnemy()
    {
        _DestroyAllEnemy();
        _SpawnEnemy();
    }
    public void _EnemyDie(int EnemyNumber)
    {
        enemyConfig[EnemyNumber].Enemy = null;
        _SpawnEnemy();
    }
    public void _SpawnEnemy()
    {
        for (int i = 0; i < enemyConfig.Length; i++)
        {
            if (enemyConfig[i].Enemy == null)
            {
                Vector3 pos = new Vector3(transform.position.x + this.enemyConfig[i].PosSpawn.x, transform.position.y + this.enemyConfig[i].PosSpawn.y, transform.position.z + this.enemyConfig[i].PosSpawn.z);
                NetworkObject Enemy = Instantiate(this.EnemyPrefabs, pos, transform.rotation);
                this.enemyConfig[i].Enemy = Enemy;
                StartCoroutine(SpawnEnemy(Enemy, i, pos));
            }
        }
    }
    private IEnumerator SpawnEnemy(NetworkObject Enemy, int EnemyNumber, Vector3 pos)
    {
        yield return new WaitForSeconds(this.TimeSpawner);
        Spawn(Enemy);
        EnemyStatus enemyStatus = Enemy.GetComponent<EnemyStatus>();
        enemyStatus.enemyInformation.spawner = this;
        enemyStatus.enemyInformation.enemyNumber = EnemyNumber;
        enemyStatus.enemyInformation.posSpawn = pos;
    }
    public void _DestroyAllEnemy()
    {
        for (int i = 0; i < enemyConfig.Length; i++)
        {
            if (enemyConfig[i].Enemy != null)
            {
                if (enemyConfig[i].Enemy.gameObject.activeSelf)
                    ServerManager.Despawn(enemyConfig[i].Enemy);
                else
                    Destroy(enemyConfig[i].Enemy.gameObject);
            }
        }
    }
}
