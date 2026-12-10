using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelection : MonoBehaviour
{
    public GameObject[] characters;
    public int selectedCharacter;
    public string[] charactersName;
    public Text name;

    private void Start()
    {
        selectedCharacter = PlayerPrefs.GetInt("SelectedCharacter", 0);
        
        foreach (GameObject skin in characters)
        {
            skin.SetActive(false);
        }

        characters[selectedCharacter].SetActive(true);
        name.text = charactersName[selectedCharacter];
    }

    public void Next()
    {
        characters[selectedCharacter].SetActive(false);
        selectedCharacter++;
        
        if (selectedCharacter == characters.Length)
        {
            selectedCharacter = 0;
        }
        characters[selectedCharacter].SetActive(true);
        name.text = charactersName[selectedCharacter];
        PlayerPrefs.SetInt("SelectedCharacter", selectedCharacter);
    }

    public void Back()
    {
        characters[selectedCharacter].SetActive(false);
        selectedCharacter--;
        
        if (selectedCharacter == -1)
        {
            selectedCharacter = characters.Length -1;
        }
        characters[selectedCharacter].SetActive(true);
        name.text = charactersName[selectedCharacter];
        PlayerPrefs.SetInt("SelectedCharacter", selectedCharacter);
    }

    public void Play()
    {
        SceneChange.MoveToScene(1);
    }
}
