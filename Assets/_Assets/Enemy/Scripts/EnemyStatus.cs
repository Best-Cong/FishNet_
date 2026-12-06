using FishNet.Object;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class EnemyStatus : StatusBase
{
    public LayerMask playerLayer;
    public LayerMask enemyLayer;
    public LayerMask wallLayer;
    public EnemyInformation enemyInformation;
    public Transform targetPlayer;
    public float discancePlayer;
    public Rigidbody rig;
    public NavMeshAgent navMeshAgent;
    public bool isAttack;
    private void Awake()
    {
        rig = GetComponent<Rigidbody>();
        navMeshAgent = GetComponent<NavMeshAgent>();
    }
    private void Update()
    {
        if (targetPlayer != null) discancePlayer = Vector3.Distance(transform.position, targetPlayer.position);
    }
    public override void OnStartServer()
    {
        base.OnStartServer();
        playerLayer = LayerMask.GetMask("Player");
        enemyLayer = LayerMask.GetMask("Enemy");
        wallLayer = LayerMask.GetMask("Wall", "Ground");
        MaxHP.Value = enemyInformation.maxHP;
        CurrentHP.Value = MaxHP.Value;
    }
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
        enemyInformation.spawner._EnemyDie(enemyInformation.enemyNumber);
    }
}
