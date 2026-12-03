using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCanvas : NetworkBehaviour
{
    public GameObject CanvasPlayer;
    public GameObject Setting_Panel;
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
        if (Input.GetKeyDown(KeyCode.Escape)) this._OpenPanel(this.Setting_Panel);
        if (Input.GetKeyDown(KeyCode.Tab)) this._OpenPanel(this.Inventory_Panel);
    }
    private void _OpenPanel(GameObject PanelOpen)
    {
        if (!this.Inventory_Panel.activeSelf && !this.BlockOpenPanel)
        {
            Cursor.lockState = CursorLockMode.None;
            this.PanelOpened = PanelOpen;
            PanelOpen.SetActive(true);
            this.BlockOpenPanel = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            this.PanelOpened.SetActive(false);
            this.BlockOpenPanel = false;
        }
    }
}
