using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int health;
    public int dealfultHealth;
    public int maxHealth;
    public int numHearts;

    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public SpriteRenderer player;
    public MovementG1 movementG1;
  

    
    void Start()
    {
        health = dealfultHealth;
    }

    
    void Update()
    {
        if (health <= 0)
        {
            gameObject.SetActive(false);
            GameManagerG1 gameManagerG1 = FindObjectOfType<GameManagerG1>();
            gameManagerG1.EndGame();

        }
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < health)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }


            if(i < numHearts)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
        }

    }

    public void AddHealth()
    {
        if (health < maxHealth)
        {
            numHearts++;
            health++;
        }
    }

    
    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            GameManagerG1 gameManagerG1 = FindObjectOfType<GameManagerG1>();
            gameManagerG1.EndGame();

        }
    }

}
