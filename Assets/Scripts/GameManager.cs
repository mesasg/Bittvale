using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using Cinemachine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    
    public GameObject[] characterPrefabs;
    int charachterIndex;
    public CinemachineVirtualCamera virtualCamera;
    

    void Start()
    {
        charachterIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);
        var initialPosition = new Vector3((float)0.5, 2);
        GameObject player = Instantiate(characterPrefabs[charachterIndex], initialPosition, Quaternion.identity);
        virtualCamera.m_Follow = player.transform;

    }

}
