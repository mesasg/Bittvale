using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MovementG1 : MonoBehaviour
{
    public float speed = 12f;
    private Rigidbody2D rigidB;
    public float maxX = 7f;
    public PlayerHealth playerHealth;
    
    private int pointsCount;
    public Text points;
    private AudioSource audioSource;
   


    void Start()
    {
        rigidB = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        
        
    }

    
    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal") * Time.fixedDeltaTime * speed;

        Vector2 newPosition = rigidB.position + Vector2.right * x;

        newPosition.x = Mathf.Clamp(newPosition.x, -maxX, maxX);

        rigidB.MovePosition(newPosition);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Obstacle":
               
                playerHealth.TakeDamage(1);
                Destroy(collision.gameObject);
                break;

            case "Collectable":
                audioSource.Play();
                pointsCount++;
                Destroy(collision.gameObject);
                points.text = pointsCount.ToString();
                break;

            case "Heart":
                playerHealth.AddHealth();
                Destroy(collision.gameObject);
                break;

            default:
                break;
        }


    }


}
