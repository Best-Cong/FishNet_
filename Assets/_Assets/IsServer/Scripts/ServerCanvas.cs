using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ServerCanvas : MonoBehaviour
{
    public ServerManager serverManager;
    public void _ResetSpawner_Button()
    {
        serverManager._ResetSpawner();
    }
}
