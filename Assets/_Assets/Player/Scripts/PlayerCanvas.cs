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

    public GameObject PanelOpened;
    public bool BlockOpenPanel;

    public Player player;
    public override void OnStartClient()
    {
        if (IsOwner)
        {
            this.CanvasPlayer.SetActive(true);
            this.Setting_Panel.SetActive(false);
            this.Inventory_Panel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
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
        if (!this.Setting_Panel.activeSelf && !this.BlockOpenPanel)
        {
            this._OpenPanel(this.Setting_Panel);
            this.IsSetting_Panel = true;
        }
        else
        {
            this.IsSetting_Panel = false;
            this._ClosePanel();
        }    
    }
    private void _Inventory()
    {
        if (!this.Inventory_Panel.activeSelf && !this.BlockOpenPanel)
            _OpenPanel(this.Inventory_Panel);
        else
            this._ClosePanel();
    }
    private void _OpenPanel(GameObject PanelOpen)
    {
        Cursor.lockState = CursorLockMode.None;
        this.PanelOpened = PanelOpen;
        PanelOpen.SetActive(true);
        this.BlockOpenPanel = true;
    }
    private void _ClosePanel()
    {
        Cursor.lockState = CursorLockMode.Locked;
        this.PanelOpened.SetActive(false);
        this.BlockOpenPanel = false;
    }
}
