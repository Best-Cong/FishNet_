using FishNet.Object;
using UnityEngine;

public class EnemyScanPlayers : NetworkBehaviour
{
    public EnemyStatus enemyStatus;
    private float scanInterval = 0.5f;
    private float _nextScanInterval;
    private void Awake()
    {
        enemyStatus = GetComponent<EnemyStatus>();
    }
    private void Update()
    {
        if (!IsServerInitialized) return;
        if (Time.time > _nextScanInterval)
        {
            _nextScanInterval = Time.time + scanInterval;
            if (enemyStatus.targetPlayer != null)
                CheckDistancePLayer();
            else
                ScanPlayers();
        }
    }
    private void CheckDistancePLayer()
    {
        //Vector3 direction = enemyStatus.targetPlayer.position - transform.position;
        //direction.y = 0f;

        //if (direction.sqrMagnitude < 0.0001f)
        //    return;

        //Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
        //transform.rotation = Quaternion.Slerp(
        //    transform.rotation,
        //    targetRotation,
        //    360f * Time.deltaTime
        //);
        float distance = Vector3.Distance(transform.position, enemyStatus.targetPlayer.position);
        if (distance > enemyStatus.enemyInformation.enemyDistanceCheckTarget || distance > enemyStatus.enemyInformation.spawner.distanceCheckTarget)
            enemyStatus.targetPlayer = null;
    }
    private void ScanPlayers()
    {
        Collider[] Scan = Physics.OverlapSphere(transform.position, enemyStatus.enemyInformation.enemyDistanceTarget, enemyStatus.playerLayer);
        if (Scan == null && Scan.Length == 0) return;
        for (int i = 0; i < Scan.Length; i++)
        {
            if (enemyStatus.targetPlayer == null)
            {
                enemyStatus.targetPlayer = Scan[i].transform;
            }
            else
            {
                if (Vector3.Distance(Scan[i].transform.position, transform.position) < Vector3.Distance(enemyStatus.targetPlayer.position, transform.position))
                {
                    enemyStatus.targetPlayer = Scan[i].transform;
                }
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, enemyStatus.enemyInformation.enemyDistanceTarget);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, enemyStatus.enemyInformation.enemyDistanceCheckTarget);
    }
}