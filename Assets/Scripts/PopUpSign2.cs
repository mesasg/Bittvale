using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUpSign2 : MonoBehaviour
{
    public GameObject popUpSign;
    public Animator animator;
    public Text popUpText;

    public void PopUp(string text)
    {
        popUpSign.SetActive(true);
        popUpText.text = text;
        animator.SetTrigger("pop");
    }
    public void disabelImage()
    {
        popUpSign.SetActive(false);
    }
}
