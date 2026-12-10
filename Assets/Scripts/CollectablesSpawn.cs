
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CollectablesSpawn : MonoBehaviour
{
    [SerializeField] GameObject[] collecPrefab;
    [SerializeField] float secondSpawn = 2f;
    [SerializeField] float minX;
    [SerializeField] float maxX;
    private GameObject collectable;
    

    private void Start()
    {
        StartCoroutine(CollectableSpawn());
    } 

   
    IEnumerator CollectableSpawn()
    {
        while (true)
        {
            var wanted = Random.Range(minX, maxX);
            var position = new Vector3(wanted, transform.position.y);
            collectable = Instantiate(collecPrefab[Random.Range(0, collecPrefab.Length)],position, Quaternion.identity);
            yield return new WaitForSeconds(secondSpawn);
            
        }
    }


    public void stop()
    {
        StopCoroutine(CollectableSpawn());
    }


}
