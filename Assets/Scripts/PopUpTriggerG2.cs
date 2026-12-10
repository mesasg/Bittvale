using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUpTriggerG2 : MonoBehaviour
{
    public Image sign;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PopUpSign pop = GameObject.FindGameObjectWithTag("GameManager").GetComponent<PopUpSign>();

        sign.enabled = true;
        pop.PopUp("Felicitaciones! Completaste el laberinto");
        
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        sign.gameObject.SetActive(false);

    }
}
