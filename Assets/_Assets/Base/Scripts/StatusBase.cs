using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class StatusBase : NetworkBehaviour
{
    public readonly SyncVar<float> CurrentHP = new SyncVar<float>();
    public readonly SyncVar<float> MaxHP = new SyncVar<float>();
    public float currentHP;
    public float MaxHPStart = 100f;
    public bool IsDie => CurrentHP.Value <= 0;
    public override void OnStartServer()
    {
        base.OnStartServer();
        this.MaxHP.Value = MaxHPStart;
        CurrentHP.Value = MaxHP.Value;
    }
    public override void OnStartClient()
    {
        base.OnStartServer();
        CurrentHP.OnChange += UpdateCurrentHP;
        MaxHP.OnChange += UpdateMaxHP;
    }
    public override void OnStopClient()
    {
        base.OnStartServer();
        CurrentHP.OnChange -= UpdateCurrentHP;
        MaxHP.OnChange -= UpdateMaxHP;
    }
    public virtual void UpdateCurrentHP(float back, float next, bool isServer)
    {
        currentHP = next;
    }
    public virtual void UpdateMaxHP(float back, float next, bool isServer)
    {

    }
    public void _TakeDamage(float Damage)
    {
        CurrentHP.Value = Mathf.Max(0, CurrentHP.Value - Damage);
    }
}
