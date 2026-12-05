using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatus : NetworkBehaviour
{
    public readonly SyncVar<float> CurrentHP = new SyncVar<float>();
    public readonly SyncVar<float> MaxHP = new SyncVar<float>();
    private float MaxHPStart = 100f;
    public Image BarHP;
    public override void OnStartServer()
    {
        base.OnStartServer();
        MaxHP.Value = MaxHPStart;
        CurrentHP.Value = MaxHP.Value;
        this.BarHP.fillAmount = CurrentHP.Value / MaxHP.Value;
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        this.CurrentHP.OnChange += _OnChangeCurrentHP;
        this.MaxHP.OnChange += _OnChangeMaxHP;
    }
    public override void OnStopClient()
    {
        base.OnStopClient();
        this.CurrentHP.OnChange -= _OnChangeCurrentHP;
        this.MaxHP.OnChange -= _OnChangeMaxHP;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I)) _TakeDamage(10);
    }
    public void _TakeDamage(float damage)
    {
        if (damage < 0) return;
        CurrentHP.Value = Mathf.Max(0, CurrentHP.Value - damage);
    }
    private void _OnChangeCurrentHP(float back, float next, bool asServer)
    {
        if (asServer) return;
        _RefreshHPUI(next, MaxHP.Value);
    }
    private void _OnChangeMaxHP(float back, float next, bool asServer)
    {
        if (asServer) return;
        _RefreshHPUI(CurrentHP.Value, next);
    }
    private void _RefreshHPUI(float currentHP, float maxHP)
    {
        if (this.BarHP == null) return;
        this.BarHP.fillAmount = currentHP / maxHP;
    }
}
