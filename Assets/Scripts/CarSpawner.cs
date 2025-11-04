using UnityEngine;
using System.Collections;

public class CarSpawner2D : MonoBehaviour
{
    [SerializeField] GameObject[] carPrefabs;
    [SerializeField] Transform[] lanePositions;
    [SerializeField] float spawnInterval = 0.5f;
    [SerializeField] float minDistanceBetweenCars = 0.5f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            TrySpawnCar();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void TrySpawnCar()
    {
        Transform lane = lanePositions[Random.Range(0, lanePositions.Length)];
        Vector3 spawnPos = lane.position;

        Collider2D hit = Physics2D.OverlapCircle(spawnPos, minDistanceBetweenCars);
        if (hit == null)
        {
            GameObject prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];
            Instantiate(prefab, spawnPos, Quaternion.identity);
        }
    }
}
