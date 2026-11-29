using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    public InputAction spawnAction;

    private float spawnPosX = 10;
    private float spawnInterval = 2.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", 2, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnRandomAnimal()
    {
        int animalIndex = Random.Range(0, 3);
        Instantiate(animalPrefabs[animalIndex], new Vector3(Random.Range(-spawnPosX, spawnPosX + 1), 0, 30)
            , animalPrefabs[animalIndex].transform.rotation);
    }
}
