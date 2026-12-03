using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : NetworkBehaviour
{
    public Player player;
    private void Update()
    {
        if (!IsOwner) return;
        if (this.player.playerCanvas.BlockOpenPanel) return;
        this._Input();
    }
    private void _Input()
    {
        if (Input.GetMouseButtonDown(0)) _MouseLeft();
        if (Input.GetMouseButtonDown(1)) _MouseRight();
    }
    private void _MouseLeft()
    {
        this.ServerAttack("Left Attack");
    }
    private void _MouseRight()
    {
        this.ServerAttack("Right Attack");
    }

    [ServerRpc]
    private void ServerAttack(string triggerName)
    {
        ObserversPlayAttack(triggerName);
    }

    [ObserversRpc]
    private void ObserversPlayAttack(string triggerName) { player.PlayAttackAnimation(triggerName); }
}
