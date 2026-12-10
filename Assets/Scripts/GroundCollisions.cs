using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCollisions : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;
        if(tag == "Collectable" || tag == "Obstacle" || tag == "Heart")
        {
            Destroy(collision.gameObject);
        }
    }
}
