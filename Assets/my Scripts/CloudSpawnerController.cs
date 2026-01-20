using UnityEngine;

public class CloudSpawnerController : MonoBehaviour
{
    //23 to -23 for y values
    [SerializeField] GameObject cloudPrefab;

    void Start()
    {
        InvokeRepeating("SpawnCloud", 0, 15);
    }

    void Update()
    {

    }

    void SpawnCloud()
    {
        int spawnLocationNum = Random.Range(-23, 23);

        Instantiate(cloudPrefab, new Vector3(transform.position.x, spawnLocationNum, 0), Quaternion.identity);
    }

}
