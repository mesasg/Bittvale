using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class HealthSpawner : MonoBehaviour
{
    [SerializeField] GameObject heartPrefab;
    [SerializeField] float secondSpawn = 70f;
    [SerializeField] float minX;
    [SerializeField] float maxX;
    public PlayerHealth playerHealth;
    private GameObject heart;

    private void Start()
    {
        StartCoroutine(HeartSpawner());
    }

    
    IEnumerator HeartSpawner()
    {
        while (true)
        {
            var wanted = Random.Range(minX, maxX);
            var position = new Vector3(wanted, transform.position.y);
            heart = Instantiate(heartPrefab, position, Quaternion.identity);
            yield return new WaitForSeconds(secondSpawn);
            
        }
    }


    public void stop()
    {
        StopCoroutine(HeartSpawner());
    }



}
