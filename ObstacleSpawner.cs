using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject capsulePrefab;
    public float spawnRate = 2f;
    public float laneWidth = 4f;

    void Start()
    {
        InvokeRepeating("SpawnCapsule", 0, spawnRate);
    }
    
    void SpawnCapsule()
    {
        float randomX = Random.Range(-laneWidth, laneWidth);
        Vector3 spawnPos = new Vector3(randomX, 0, transform.position.z);
        ObjectPooler.Instance.SpawnFromPool("Human", spawnPos, Quaternion.identity);
    }
}