using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviour
{
    public void _Play()
    {
        SceneManager.LoadScene("Game");
    }
    public void _PlayTest()
    {
        SceneManager.LoadScene("Test");
    }
}
