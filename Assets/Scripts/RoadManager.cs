using JetBrains.Annotations;
using UnityEngine;

public class RoadManager : MonoBehaviour
{
    public GameObject roadPrefab;
    public float roadLength;
    public float roadCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject Road = Instantiate(roadPrefab);
            Road.transform.position = new Vector3 (0, 0, roadLength * roadCount);
            roadCount++;
        }


    }

    public void SpawnARoad()
    {
         GameObject Road = Instantiate(roadPrefab);
         Road.transform.position = new Vector3(0, 0, roadLength * roadCount);
         roadCount++;
    }

    
}
