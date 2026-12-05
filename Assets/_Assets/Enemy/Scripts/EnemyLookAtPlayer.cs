using FishNet.Object;
using UnityEngine;

public class EnemyTargetDetector : NetworkBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectRadius = 15f;
    [SerializeField] private float scanInterval = 0.25f;
    [SerializeField] private LayerMask playerLayer;

    private readonly Collider[] _hitBuffer = new Collider[16];
    private float _nextScanTime;
    private Transform _currentTarget;

    public Transform CurrentTarget => _currentTarget;

    private void Update()
    {
        if (!IsServerInitialized) return;

        if (Time.time >= _nextScanTime)
        {
            _nextScanTime = Time.time + scanInterval;
            ScanNearestPlayer();
        }
    }

    private void ScanNearestPlayer()
    {
        int count = Physics.OverlapSphereNonAlloc(
            transform.position,
            detectRadius,
            _hitBuffer,
            playerLayer,
            QueryTriggerInteraction.Ignore
        );

        float bestDistSqr = float.MaxValue;
        Transform nearest = null;

        for (int i = 0; i < count; i++)
        {
            Collider col = _hitBuffer[i];
            if (col == null) continue;

            // Nếu Collider nằm ở object con (như Hitbox/Body), lấy root hoặc component Player
            Transform candidate = col.transform.root;
            if (!candidate.gameObject.activeInHierarchy) continue;

            float distSqr = (candidate.position - transform.position).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                nearest = candidate;
            }
        }

        _currentTarget = nearest;
    }
}