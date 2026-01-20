using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class PigSpawnerController : MonoBehaviour
{
    [SerializeField] protected GameObject[] spawnLocations;

    [SerializeField] GameObject[] objectPrefab;
    [SerializeField] int spawnStartDelay;
    [SerializeField] int spawnRate;

    void Start()
    {
        InvokeRepeating("InstantiatePigOnRandomLocation", spawnStartDelay, spawnRate);
    }


    void InstantiatePigOnRandomLocation()
    {
        int index = Random.Range(0, objectPrefab.Length);

        int spawnLocationNum = Random.Range(0, spawnLocations.Length);

        GameObject obj = Instantiate(objectPrefab[index], spawnLocations[spawnLocationNum].transform.position, quaternion.identity);
        obj.transform.position = new Vector3(obj.transform.position.x, obj.transform.position.y, 0);
    }
}
