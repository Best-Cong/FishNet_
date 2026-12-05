using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

public class PlayerCombat : NetworkBehaviour
{
    public Player player;
    public float AttackCooldown = 0.5f;
    public float ClientNextAttackTime;
    public float ServerNextAttackTime;
    public float RemainingCooldown => Mathf.Max(0f, ClientNextAttackTime - Time.time);
    public bool IsOnCooldown => RemainingCooldown > 0;
    public LayerMask AttackLayer;
    private void Update()
    {
        if (!IsOwner) return;
        if (this.player.playerCanvas.BlockOpenPanel) return;
        this._Input();
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        AttackLayer = LayerMask.GetMask("Player", "Enemy");
    }
    private void _Input()
    {
        if (Input.GetMouseButtonDown(0) && !IsOnCooldown) _MouseLeft();
    }
    private void _MouseLeft()
    {
        this.ClientNextAttackTime = Time.time + AttackCooldown;
        this.ServerAttack("Left Attack");
    }

    [ServerRpc]
    private void ServerAttack(string triggerName)
    {
        if (Time.time < ServerNextAttackTime) return;
        ServerNextAttackTime = Time.time + AttackCooldown;
        _TakeDamager();
        ObserversPlayAttack(triggerName);
    }

    [ObserversRpc]
    private void ObserversPlayAttack(string triggerName)
    {
        player.PlayAttackAnimation(triggerName);
    }
    private void _TakeDamager()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 2f, AttackLayer);
        foreach (Collider hit in hits)
        {
            if (hit.transform.root == transform.root) continue;

            if (hit.TryGetComponent(out StatusBase damageable) ||
                hit.GetComponentInParent<StatusBase>() is { } parentDamageable && (damageable = parentDamageable) != null)
            {
                damageable._TakeDamage(10);
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, 2);
    }
}
