using FishNet.Object;
using System;
using UnityEngine;

[Serializable]
public struct EnemyConfig
{
    public NetworkObject Enemy;
    public Vector3 PosSpawn;
}
[Serializable]
public struct EnemyInformation
{
    public Spawner spawner;
    public int enemyNumber;
    public float maxHP;
    public float moveSpeed;
    public float enemyDistanceTarget;
    public float enemyDistanceCheckTarget;
    public Vector3 posSpawn;
    public float radius;
    public float rayDistanceEnemy;
    public float rayDistanceWall;
    public float rayDistanceWallUp;
    public EnemyInformation(
        Spawner spawner,
        int enemyNumber,
        float maxHP,
        float moveSpeed = 2f,
        float enemyDistanceTarget = 15f,
        float enemyDistanceCheckTarget = 15f,
        Vector3 posSpawn = default,
        float radius = 0.5f,
        float rayDistanceEnemy = 1f,
        float rayDistanceWall = 1.5f,
        float rayDistanceWallUp = 2f)
    {
        this.spawner = spawner;
        this.enemyNumber = enemyNumber;
        this.maxHP = maxHP;
        this.moveSpeed = moveSpeed;
        this.enemyDistanceTarget = enemyDistanceTarget;
        this.enemyDistanceCheckTarget = enemyDistanceCheckTarget;
        this.posSpawn = posSpawn;
        this.radius = radius;
        this.rayDistanceEnemy = rayDistanceEnemy;
        this.rayDistanceWall = rayDistanceWall;
        this.rayDistanceWallUp = rayDistanceWallUp;
    }
}