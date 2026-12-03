using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : NetworkBehaviour
{
    public Player player;
    public float AttackCooldown = 0.5f;
    public float ClientNextAttackTime;
    public float ServerNextAttackTime;
    public float RemainingCooldown => Mathf.Max(0f, ClientNextAttackTime - Time.time);
    public bool IsOnCooldown => RemainingCooldown > 0;
    private void Update()
    {
        if (!IsOwner) return;
        if (this.player.playerCanvas.BlockOpenPanel) return;
        this._Input();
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
        ObserversPlayAttack(triggerName);
    }

    [ObserversRpc]
    private void ObserversPlayAttack(string triggerName)
    {
        player.PlayAttackAnimation(triggerName);
    }
}
