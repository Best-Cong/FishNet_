using FishNet;
using FishNet.Transporting;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ConnectionType
{
    Host,
    Client
}
public class ConnectionHandler : MonoBehaviour
{
    public ConnectionType connectionType;

//#if UNITY_EDITOR
//    private void OnEnable()
//    {
//        InstanceFinder.ClientManager.OnClientConnectionState += OnClientConnectionState;
//    }
//    private void OnDisable()
//    {
//        InstanceFinder.ClientManager.OnClientConnectionState -= OnClientConnectionState;
//    }
//    private void OnClientConnectionState(ClientConnectionStateArgs args)
//    {
//        if (args.ConnectionState == LocalConnectionState.Stopping)
//        {
//            UnityEditor.EditorApplication.isPlaying = false;
//        }
//    }
//#endif


    private void Start()
    {
#if UNITY_EDITOR
        InstanceFinder.ServerManager.StartConnection();
        InstanceFinder.ClientManager.StartConnection();
#else
        InstanceFinder.ClientManager.StartConnection();
#endif
    }
    //private void Start()
    //{
    //    if (connectionType == ConnectionType.Host)
    //    {
    //        InstanceFinder.ServerManager.StartConnection();
    //        InstanceFinder.ClientManager.StartConnection();
    //    }
    //    else
    //    {
    //        InstanceFinder.ClientManager.StartConnection();
    //    }
    //}
}
