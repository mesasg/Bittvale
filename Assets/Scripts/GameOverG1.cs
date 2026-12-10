using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverG1 : MonoBehaviour
{
    public GameObject gameOver;
    public Animator animator;
    public Text points;

    public void PopUp(string text)
    {
        gameOver.SetActive(true);
        points.text = text;
        animator.SetTrigger("open");
    }
}
