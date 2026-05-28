using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Spawner : MonoBehaviour
{

    [SerializeField] List<GameObject> enemyPrefabs = new List<GameObject>();
    [SerializeField] Transform spawnpoint;
    [SerializeField] int spawnInterval = 10;
    void Start()
    {
        StartCoroutine(SpawnEnemy());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator SpawnEnemy()
    {
        int spawnLimit = 6;
        int spawnCounter = 0;
        while (true)
        {
            int index = Random.Range(0, enemyPrefabs.Count);
            Instantiate(enemyPrefabs[index], spawnpoint.position, spawnpoint.rotation);
            spawnCounter++;
            yield return new WaitForSeconds(spawnInterval);
            if(spawnCounter == spawnLimit)
            {
                break;
            }
        }
    }
}
