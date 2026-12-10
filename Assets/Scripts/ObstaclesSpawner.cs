using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstaclesSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] obstacPrefab;
    [SerializeField] float secondSpawn = 1.5f;
    [SerializeField] float minX;
    [SerializeField] float maxX;
    private GameObject obstacle;
    PlayerHealth playerHealth;

    private void Start()
    {
        StartCoroutine(ObstacleSpawn());
    }


    IEnumerator ObstacleSpawn()
    {
        while (true)
        {
            var wanted = Random.Range(minX, maxX);
            var position = new Vector3(wanted, transform.position.y);
            obstacle = Instantiate(obstacPrefab[Random.Range(0, obstacPrefab.Length)], position, Quaternion.identity);
            yield return new WaitForSeconds(secondSpawn);
           
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerHealth.TakeDamage(1);
        }
    }

    public void stop()
    {
        StopCoroutine(ObstacleSpawn());
    }







}
