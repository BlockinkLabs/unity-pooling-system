
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [SerializeField] private FishPool fishPool;
    [SerializeField] private Transform viewTarget;

    [SerializeField] private int spawnChunkSize;
    [SerializeField] private int spawnChunkExtents;
    [SerializeField] private float spawnProbability;
    [SerializeField] private float despawnDistance;
    [SerializeField] private float despawnCheckTime;
    [SerializeField] private int minSchoolSize;
    [SerializeField] private int maxSchoolSize;
    [SerializeField] private float schooolRadius;

    private HashSet<FishController> _fishes = new();
    private Vector2Int _viewChunk;

    private void Awake()
    {
        StartCoroutine(DespawnCoroutine());
    }

    private void Update()
    {
        Vector2Int viewChunk = WorldToChunkPosition(viewTarget.position);
        if(viewChunk == _viewChunk)
            return;
        _viewChunk = viewChunk;

        for(int y=-spawnChunkExtents; y<=spawnChunkExtents; y++)
        {
            for(int x=-spawnChunkExtents; x<= spawnChunkExtents; x++)
            {
                bool canSpawn = Random.Range(0, 1.0f) <= spawnProbability;
                if(!canSpawn)
                    continue;

                Vector3 worldPosition = ChunkToWorldPosition(new Vector2Int(x, y));
                Vector3 relativePosition = viewTarget.position + worldPosition;

                int fishCount = Random.Range(minSchoolSize, maxSchoolSize);

                for(int i=0; i<fishCount; i++)
                {
                    FishController fish = fishPool.Get();
                    Vector3 offset = Random.onUnitSphere * schooolRadius;
                    Vector3 position = relativePosition + offset;

                    fish.transform.position = position;
                    fish.Target = position;
                    _fishes.Add(fish);
                }
            }
        }
    }

    private IEnumerator DespawnCoroutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(despawnCheckTime);

            FishController[] fishes = _fishes.ToArray();
            foreach(var fish in fishes)
            {
                if(Vector3.Distance(fish.transform.position, viewTarget.position) < despawnDistance)
                    continue;

                _fishes.Remove(fish);
                fishPool.Release(fish);
            }
        }
    }

    private Vector2Int WorldToChunkPosition(Vector3 position)
    {
        return new Vector2Int()
        {
            x = Mathf.FloorToInt(position.x / spawnChunkSize),
            y = Mathf.FloorToInt(position.z / spawnChunkSize)
        };
    }

    private Vector3 ChunkToWorldPosition(Vector2Int chunk)
    {
        return new Vector3()
        {
            x = chunk.x * spawnChunkSize,
            y = 0,
            z = chunk.y * spawnChunkSize
        };
    }
}