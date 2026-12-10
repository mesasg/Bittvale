using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUpTrigger : MonoBehaviour
{
    public Image sign1;
    public Image sign2;

    private void OnCollisionEnter2D(Collision2D collision)
    {

        PopUpSign pop = GameObject.FindGameObjectWithTag("GameManager").GetComponent<PopUpSign>();
        PopUpSign2 pop2 = GameObject.FindGameObjectWithTag("GameManager").GetComponent<PopUpSign2>();

        if (gameObject.name == "Game1")
        {
            sign1.enabled = true;
            pop.PopUp("Lluvia de Cosechas");
        }
        if (gameObject.name == "Game2")
        {
            sign2.enabled = true;
            pop2.PopUp("Laberinto");
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        sign1.gameObject.SetActive(false);

        sign2.gameObject.SetActive(false);
    }
   
}
