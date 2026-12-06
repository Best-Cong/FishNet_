using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMove : NetworkBehaviour
{
    public EnemyStatus enemyStatus;
    private void Awake()
    {
        enemyStatus = GetComponent<EnemyStatus>();
    }
    private void Update()
    {
        if (!IsServerInitialized) return;
        if (enemyStatus.targetPlayer != null)
        {
            UpdateMovement();
        }
        else 
        {
            if (enemyStatus.targetPlayer == null && transform.position == enemyStatus.enemyInformation.posSpawn)
            {
                enemyStatus.navMeshAgent.isStopped = true;
            }
            else
            {
                enemyStatus.navMeshAgent.isStopped = false;
                enemyStatus.navMeshAgent.SetDestination(enemyStatus.enemyInformation.posSpawn);
            }
        }
    }
    private void UpdateMovement()
    {
        Vector3 origin = transform.position + Vector3.up * 1f;
        float checkDist = 1.5f;

        bool hasEnemyAhead = Physics.Raycast(
            origin,
            transform.forward,
            out RaycastHit hit,
            checkDist,
            enemyStatus.enemyLayer
        );
        Debug.DrawRay(origin, transform.forward * checkDist, hasEnemyAhead ? Color.red : Color.green);

        enemyStatus.navMeshAgent.isStopped = false;
        enemyStatus.navMeshAgent.SetDestination(enemyStatus.targetPlayer.position);
    }
}
