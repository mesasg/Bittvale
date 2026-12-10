using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{
    public float speed;
    public Animator animator;
    public float maxX;
    public float maxY;
    public float minX;
    public float minY;

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        transform.Translate(x * Time.deltaTime * speed, y * Time.deltaTime * speed, 0);

        Vector3 direction = new Vector3 (x, y);
        transform.position += direction * speed * Time.deltaTime;

        AnimateMovement(direction);
        
    }

    void AnimateMovement(Vector3 direction)
    {
        if(animator != null)
        {
            if(direction.magnitude > 0)
            {
                animator.SetBool("isMoving", true);

                animator.SetFloat("horizontal", direction.x);
                animator.SetFloat("vertical", direction.y);

            }
            else
            {
                animator.SetBool("isMoving", false);
            }
        }
        else
        {
            Debug.LogWarning("null");
        }
    }


}
