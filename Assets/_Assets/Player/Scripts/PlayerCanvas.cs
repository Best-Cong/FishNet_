using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCanvas : NetworkBehaviour
{
    public GameObject CanvasPlayer;
    public GameObject Setting_Panel;
    public bool IsSetting_Panel;
    public GameObject Inventory_Panel;

    public Player player;
    public override void OnStartClient()
    {
        if (IsOwner)
        {
            this.CanvasPlayer.SetActive(true);
            this.Setting_Panel.SetActive(false);
            this.Inventory_Panel.SetActive(false);
        }
        else
        {
            Destroy(this.CanvasPlayer);
            this.CanvasPlayer = null;
        }
    }
    private void Update()
    {
        if (!IsOwner) return;
        this._Input();
    }
    private void _Input()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) this._Setting();
        if (Input.GetKeyDown(KeyCode.Tab)) this._Inventory();
    }
    private void _Setting()
    {
        if (this.Setting_Panel.activeSelf)
        {
            this.Setting_Panel.SetActive(false);
            this.IsSetting_Panel = false;
        }
        else
        {
            this.Setting_Panel.SetActive(true);
            this.IsSetting_Panel = true;
        }    
    }
    private void _Inventory()
    {
        if (this.Inventory_Panel.activeSelf)
            this.Inventory_Panel.SetActive(false);
        else
            this.Inventory_Panel.SetActive(true);
    }
}
