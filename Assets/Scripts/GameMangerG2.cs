using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameMangerG2 : MonoBehaviour
{
    public GameObject[] characterPrefabs;
    int charachterIndex;
    public CinemachineVirtualCamera virtualCamera;

    void Start()
    {
        charachterIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);
        var initialPosition = new Vector3((float)-0.6, -11);
        GameObject player = Instantiate(characterPrefabs[charachterIndex], initialPosition, Quaternion.identity);
        virtualCamera.m_Follow = player.transform;

    }
}
