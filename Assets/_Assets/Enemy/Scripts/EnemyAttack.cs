using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    private EnemyStatus enemyStatus;
    public float rangeAttack = 1f;
    private Vector3 pos;
    private void Awake()
    {
        enemyStatus = GetComponent<EnemyStatus>();
    }
    private void Update()
    {
        if (enemyStatus.discancePlayer < rangeAttack * 2 - 1f)
        {
            enemyStatus.navMeshAgent.isStopped = true;
            if (!enemyStatus.isAttack) StartCoroutine(AttackDelay());
        }
    }
    private IEnumerator AttackDelay()
    {
        enemyStatus.isAttack = true;
        yield return new WaitForSeconds(0.5f);
        Attack();
        yield return new WaitForSeconds(0.7f);
        enemyStatus.isAttack = false;
    }
    private void Attack()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 2f, enemyStatus.playerLayer);
        foreach (Collider hit in hits)
        {
            if (hit.transform.root == transform.root) continue;

            if (hit.TryGetComponent(out PlayerStatus damageable) ||
                hit.GetComponentInParent<PlayerStatus>() is { } parentDamageable && (damageable = parentDamageable) != null)
            {
                damageable._TakeDamage(10);
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        pos = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z + 1);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pos, rangeAttack);
    }
}
