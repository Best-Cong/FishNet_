using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatus : NetworkBehaviour
{
    public readonly SyncVar<float> CurrentHP = new SyncVar<float>();
    public readonly SyncVar<float> MaxHP = new SyncVar<float>();
    public override void OnStartServer()
    {
        base.OnStartServer();
        CurrentHP.Value = MaxHP.Value;
    }
    public void _DamageReciver(float damages)
    {
        this.CurrentHP.Value -= damages;
    }
}
