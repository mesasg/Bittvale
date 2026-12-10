using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManagerG1 : MonoBehaviour
{
  
    MovementG1 movementG1;
    string finalPoints;
    GameOverG1 gameOverG1;
    public SpriteRenderer player;
    
    public Canvas gameScreen;

  

    void Start()
    {
     
        movementG1 = FindObjectOfType<MovementG1>();
        gameOverG1 = FindObjectOfType<GameOverG1>();
    }

    public void EndGame()
    {

        gameScreen.enabled = false;
        player.enabled = false;
        movementG1.enabled = false;
        
        finalPoints = movementG1.points.text;
        gameOverG1.PopUp(finalPoints);

    }
}
